using System;
using System.Collections.Generic;
using ALotOfDamage.Core;
using ALotOfDamage.Infrastructure;
using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;
using VContainer;

namespace ALotOfDamage.World
{
    // Monta em jogo o bloco em que o jogador está (terreno, vegetação e construções), troca de bloco
    // quando ele chega numa passagem e avisa o minimapa. No mapa, só vale na região do mundo em blocos
    // (RegrasDoMundo.UsaBlocos): aí desliga a ilha e leva monstros e coleta para o bloco atual.
    // Roda antes dos outros para o chão e o NavMesh existirem quando eles começam
    [DefaultExecutionOrder(-50)]
    public class MundoDosBlocos : MonoBehaviour
    {
        ConsultarCampanha consultarCampanha;
        BlocoDoJogador blocoDoJogador;
        FluxoDeEncontro encontro;

        [Inject]
        public void Construir(ConsultarCampanha consultarCampanha, BlocoDoJogador blocoDoJogador, FluxoDeEncontro encontro)
        {
            this.consultarCampanha = consultarCampanha;
            this.blocoDoJogador = blocoDoJogador;
            this.encontro = encontro;
        }

        const float PassoDaMalha = 1.5f;
        const float MetrosPorTextura = 64f / 12f;
        const float MetrosPorPixelDaPeca = 0.7f / 12f;

        public Transform jogador;
        public MovimentoDoJogador movimento;
        public CameraIsometrica camera_;
        public Material materialBase;      // URP Lit
        public Material materialDosSprites;
        public Texture2D grama, terra, rocha, agua, trigo, areia;
        public Texture2D[] pecas;          // sprites de natureza, achados pelo nome
        public Texture2D mapaDoMundo;
        public int coluna = RegrasDoMundo.ColunaInicial, linha = RegrasDoMundo.LinhaInicial;

        [Tooltip("Cena de teste dos blocos: monta o mundo em qualquer região da campanha")]
        public bool sempre;

        [Header("Mapa da campanha (vazios na cena de teste dos blocos)")]
        public CenarioDaRegiao cenario;     // fica só com luz, névoa e pós-processamento
        public GameObject muralha;          // a parede da ilha
        public MiniMapa miniMapaDaIlha;
        public InimigoDoMapa[] monstros = new InimigoDoMapa[0];
        public PontoDeColeta[] coletas = new PontoDeColeta[0];

        readonly Dictionary<string, Material> materiais = new Dictionary<string, Material>();
        byte[] grade;
        RelevoDoBloco relevo;
        Transform bloco;
        Mesh malha, malhaDoEntorno;
        MiniMapaDosBlocos miniMapa;
        readonly HashSet<InimigoDoMapa> semLugar = new HashSet<InimigoDoMapa>();

        void Start()
        {
            if (!sempre && consultarCampanha != null && !consultarCampanha.Executar().MundoEmBlocos)
            {
                enabled = false;
                return;
            }
            if (cenario)
            {
                cenario.soAmbiente = true;
                if (cenario.TryGetComponent<NavMeshSurface>(out var navDaIlha)) navDaIlha.enabled = false;
            }
            if (muralha) muralha.SetActive(false);
            if (miniMapaDaIlha) miniMapaDaIlha.gameObject.SetActive(false);
            if (blocoDoJogador != null) (coluna, linha) = blocoDoJogador.Atual;

            miniMapa = gameObject.AddComponent<MiniMapaDosBlocos>();
            miniMapa.Montar(jogador, mapaDoMundo);
            grade = Resources.Load<TextAsset>("terreno_campos").bytes;
            Montar();
            // de volta da batalha ou da cidade, o MovimentoDoJogador já leva ao ponto de onde saiu
            if (encontro != null && encontro.TemPosicaoDeRetorno) return;
            var (x, z) = relevo.Chegada(Direcao.Sul);
            Levar(x, z);
        }

        void Update()
        {
            var p = jogador.position;
            float meio = relevo.Lado / 2;
            Direcao? d = p.x > meio - 3 ? Direcao.Leste : p.x < 3 - meio ? Direcao.Oeste
                : p.z > meio - 3 ? Direcao.Norte : p.z < 3 - meio ? Direcao.Sul : (Direcao?)null;
            if (d == null || !MapaDosCamposVerdes.TemPassagem(coluna, linha, d.Value)) return;

            (coluna, linha) = MapaDosCamposVerdes.Vizinho(coluna, linha, d.Value);
            blocoDoJogador?.Guardar(coluna, linha);
            Montar();
            // chega na mesma altura da borda: o terreno continua de um bloco no outro
            float aoLongo = d == Direcao.Leste || d == Direcao.Oeste ? p.z : p.x;
            var (x, z) = relevo.Chegada(RegrasDoMundo.Oposta(d.Value), aoLongo);
            Levar(x, z);
        }

        void Levar(float x, float z)
        {
            movimento.Teletransportar(new Vector3(x, relevo.Altura(x, z) + 1.1f, z));
            camera_.Saltar();
        }

        void Montar()
        {
            if (bloco) { bloco.gameObject.SetActive(false); Destroy(bloco.gameObject); Destroy(malha); Destroy(malhaDoEntorno); }
            relevo = new RelevoDoBloco(grade, coluna, linha);
            bloco = new GameObject(MapaDosCamposVerdes.Nome(coluna, linha)).transform;
            MontarTerreno();
            MontarEntorno();
            var vegetacao = VegetacaoDoBloco.Do(relevo);
            var construcoes = ConstrucoesDoBloco.Do(relevo);
            foreach (var item in vegetacao) Plantar(item);
            foreach (var c in construcoes) Construir(c);
            AssarNavMesh();
            Povoar();
            miniMapa.MostrarBloco(coluna, linha, relevo, vegetacao, construcoes);
        }

        // ---------- monstros e coleta ----------

        // NavMesh só do bloco (chão, paredes, árvores e construções), para os monstros vagarem
        void AssarNavMesh()
        {
            if (monstros.Length == 0) return;
            var superficie = bloco.gameObject.AddComponent<NavMeshSurface>();
            superficie.collectObjects = CollectObjects.Children;
            superficie.useGeometry = NavMeshCollectGeometry.PhysicsColliders;
            superficie.BuildNavMesh();
        }

        // Monstros e pontos de coleta vão para lugares livres do bloco; o que não couber fica escondido
        void Povoar()
        {
            var lugares = relevo.Lugares(monstros.Length + coletas.Length, 1);
            string nome = MapaDosCamposVerdes.Nome(coluna, linha);
            int i = 0;
            foreach (var m in monstros)
            {
                // só reativa quem foi escondido por falta de lugar: o chefe fora do estágio de chefe continua desligado
                if (i >= lugares.Count) { if (m.gameObject.activeSelf) { semLugar.Add(m); m.gameObject.SetActive(false); } continue; }
                if (semLugar.Remove(m)) m.gameObject.SetActive(true);
                m.Reposicionar(Lugar(lugares[i++], 1), nome);
            }
            foreach (var c in coletas)
            {
                bool cabe = i < lugares.Count;
                c.gameObject.SetActive(cabe);
                if (cabe) c.Reposicionar(Lugar(lugares[i++], 0));
            }
        }

        Vector3 Lugar((float X, float Z) l, float acima) => new Vector3(l.X, relevo.Altura(l.X, l.Z) + acima, l.Z);

        // ---------- terreno ----------

        // Chão em quadrados de "passo" metros, uma submalha por terreno; "miolo" deixa um buraco no meio
        Mesh MalhaDoChao(float total, float passoPedido, float miolo)
        {
            int lados = Mathf.RoundToInt(total / passoPedido);
            float passo = total / lados, meio = total / 2;
            var vertices = new List<Vector3>(lados * lados * 4);
            var uvs = new List<Vector2>(lados * lados * 4);
            var partes = new List<int>[Enum.GetValues(typeof(Terreno)).Length];
            for (int p = 0; p < partes.Length; p++) partes[p] = new List<int>();

            for (int j = 0; j < lados; j++)
            for (int i = 0; i < lados; i++)
            {
                float x0 = i * passo - meio, z0 = j * passo - meio, x1 = x0 + passo, z1 = z0 + passo;
                if (Mathf.Abs(x0 + passo / 2) < miolo && Mathf.Abs(z0 + passo / 2) < miolo) continue;
                var a = new Vector3(x0, relevo.Altura(x0, z0), z0);
                var b = new Vector3(x0, relevo.Altura(x0, z1), z1);
                var c = new Vector3(x1, relevo.Altura(x1, z1), z1);
                var d = new Vector3(x1, relevo.Altura(x1, z0), z0);
                bool paredao = Mathf.Max(a.y, b.y, c.y, d.y) - Mathf.Min(a.y, b.y, c.y, d.y) > passo;
                int parte = (int)(paredao ? Terreno.Montanha : relevo.Tipo(x0 + passo / 2, z0 + passo / 2));

                int n = vertices.Count;
                foreach (var v in new[] { a, b, c, d })
                {
                    vertices.Add(v);
                    uvs.Add((paredao ? new Vector2(v.x + v.z, v.y) : new Vector2(v.x, v.z)) / MetrosPorTextura);
                }
                partes[parte].AddRange(new[] { n, n + 1, n + 2, n, n + 2, n + 3 });
            }

            var nova = new Mesh { indexFormat = IndexFormat.UInt32 };
            nova.SetVertices(vertices);
            nova.SetUVs(0, uvs);
            nova.subMeshCount = partes.Length;
            for (int p = 0; p < partes.Length; p++) nova.SetTriangles(partes[p], p);
            nova.RecalculateNormals();
            nova.RecalculateBounds();
            return nova;
        }

        // na ordem do enum Terreno
        Material[] MateriaisDoChao() => new[]
        {
            Textura(grama), Textura(terra), Textura(agua), Textura(areia), Tingida(grama, "#B0C0A0"),
            Tingida(rocha, "#C09070"), Tingida(rocha, "#706068"), Tingida(grama, "#B0A878"), Cor("#E8601C"),
        };

        void MontarTerreno()
        {
            float meio = relevo.Lado / 2;
            malha = MalhaDoChao(relevo.Lado, PassoDaMalha, 0);
            var go = new GameObject("Terreno", typeof(MeshFilter), typeof(MeshRenderer), typeof(MeshCollider));
            go.transform.SetParent(bloco, false);
            go.GetComponent<MeshFilter>().sharedMesh = malha;
            go.GetComponent<MeshCollider>().sharedMesh = malha;
            go.GetComponent<MeshRenderer>().sharedMaterials = MateriaisDoChao();

            // paredes invisíveis na beira; onde há passagem, a troca de bloco acontece antes de encostar
            for (int i = 0; i < 4; i++)
            {
                var giro = Quaternion.Euler(0, i * 90, 0);
                var parede = new GameObject("Beirada", typeof(BoxCollider));
                parede.transform.SetParent(bloco, false);
                parede.transform.SetPositionAndRotation(giro * new Vector3(0, 12, meio + 0.5f), giro);
                parede.GetComponent<BoxCollider>().size = new Vector3(relevo.Lado + 2, 30, 1);
            }
        }

        // Continuação do mundo em volta do bloco, só para ver: as mesmas texturas, um pouco escurecidas,
        // e as árvores e pedras vizinhas mais próximas, sem colisão
        void MontarEntorno()
        {
            const float Margem = 120, Passo = 3, MargemDasArvores = 40;
            float meio = relevo.Lado / 2;
            malhaDoEntorno = MalhaDoChao(relevo.Lado + 2 * Margem, Passo, meio);

            var originais = MateriaisDoChao();
            var escuros = new Material[originais.Length];
            for (int i = 0; i < originais.Length; i++)
            {
                string chave = "entorno " + i;
                if (!materiais.TryGetValue(chave, out escuros[i]))
                    materiais[chave] = escuros[i] = new Material(originais[i]) { color = originais[i].color * 0.85f };
            }
            var go = new GameObject("Entorno", typeof(MeshFilter), typeof(MeshRenderer));
            go.transform.SetParent(bloco, false);
            go.GetComponent<MeshFilter>().sharedMesh = malhaDoEntorno;
            go.GetComponent<MeshRenderer>().sharedMaterials = escuros;

            for (int dl = -1; dl <= 1; dl++)
            for (int dc = -1; dc <= 1; dc++)
            {
                int c = coluna + dc, l = linha + dl;
                if ((dc == 0 && dl == 0) || c < 0 || l < 0 || c >= MapaDosCamposVerdes.Lado || l >= MapaDosCamposVerdes.Lado) continue;
                foreach (var item in VegetacaoDoBloco.Do(new RelevoDoBloco(grade, c, l)))
                {
                    var vizinho = item;
                    vizinho.X += dc * relevo.Lado;
                    vizinho.Z -= dl * relevo.Lado;
                    if (vizinho.Raio <= 0 || Mathf.Max(Mathf.Abs(vizinho.X), Mathf.Abs(vizinho.Z)) > meio + MargemDasArvores) continue;
                    vizinho.Raio = 0;
                    Plantar(vizinho);
                }
            }
        }

        Material Textura(Texture2D t)
        {
            if (materiais.TryGetValue(t.name, out var m)) return m;
            t.wrapMode = TextureWrapMode.Repeat;
            m = new Material(materialBase) { mainTexture = t, color = Color.white };
            m.SetFloat("_Smoothness", 0.05f);
            return materiais[t.name] = m;
        }

        Material Tingida(Texture2D t, string hex)
        {
            if (materiais.TryGetValue(t.name + hex, out var m)) return m;
            m = new Material(Textura(t));
            ColorUtility.TryParseHtmlString(hex, out var cor);
            m.color = cor;
            return materiais[t.name + hex] = m;
        }

        Material Cor(string hex)
        {
            if (materiais.TryGetValue(hex, out var m)) return m;
            ColorUtility.TryParseHtmlString(hex, out var cor);
            m = new Material(materialBase) { mainTexture = null, color = cor };
            m.SetFloat("_Smoothness", 0.05f);
            return materiais[hex] = m;
        }

        // ---------- vegetação ----------

        void Plantar(ItemDoBloco item)
        {
            var textura = Array.Find(pecas, t => t.name == item.Peca);
            if (!textura) return;
            if (!materiais.TryGetValue("peca " + item.Peca, out var material))
                materiais["peca " + item.Peca] = material = new Material(materialDosSprites) { mainTexture = textura };

            var raiz = new GameObject(item.Peca).transform;
            raiz.SetParent(bloco, false);
            raiz.position = new Vector3(item.X, relevo.Altura(item.X, item.Z), item.Z);
            raiz.gameObject.AddComponent<Billboard>();
            var tamanho = new Vector2(textura.width, textura.height) * (item.Escala * MetrosPorPixelDaPeca);
            var quad = Primitiva(PrimitiveType.Quad, raiz, new Vector3(0, tamanho.y / 2, 0), new Vector3(tamanho.x, tamanho.y, 1), material, false);
            quad.localRotation = Quaternion.identity;

            if (item.Raio <= 0) return;
            var colisor = raiz.gameObject.AddComponent<CapsuleCollider>();
            colisor.radius = item.Raio;
            colisor.height = 4;
            colisor.center = new Vector3(0, 2, 0);
        }

        // ---------- construções ----------

        static Transform Primitiva(PrimitiveType tipo, Transform pai, Vector3 posicao, Vector3 escala, Material material, bool solida = true)
        {
            var go = GameObject.CreatePrimitive(tipo);
            if (!solida) Destroy(go.GetComponent<Collider>());
            go.transform.SetParent(pai, false);
            go.transform.localPosition = posicao;
            go.transform.localScale = escala;
            go.GetComponent<MeshRenderer>().sharedMaterial = material;
            return go.transform;
        }

        void Construir(Construcao c)
        {
            var raiz = new GameObject(c.Tipo.ToString()).transform;
            raiz.SetParent(bloco, false);
            float x = c.X, z = c.Z;
            raiz.SetPositionAndRotation(new Vector3(x, relevo.Altura(x, z), z), Quaternion.Euler(0, c.Giro, 0));

            Material madeira = Cor("#7A5232"), escuro = Cor("#4A3220"), pedra = Textura(rocha), preto = Cor("#101010");
            Transform Caixa(float px, float py, float pz, float lx, float ly, float lz, Material m, bool solida = true) =>
                Primitiva(PrimitiveType.Cube, raiz, new Vector3(px, py, pz), new Vector3(lx, ly, lz), m, solida);
            void Telhado(float largura, float altura, float fundo, Material m)
            {
                float agua_ = largura * 0.62f;
                Caixa(-largura / 4, altura, 0, agua_, 0.35f, fundo, m, false).localRotation = Quaternion.Euler(0, 0, 35);
                Caixa(largura / 4, altura, 0, agua_, 0.35f, fundo, m, false).localRotation = Quaternion.Euler(0, 0, -35);
            }

            switch (c.Tipo)
            {
                case TipoDeConstrucao.Casa:
                    Caixa(0, 2, 0, 8, 4, 6, pedra);
                    Telhado(8.6f, 5.2f, 7, Cor("#A04830"));
                    Caixa(0, 1.2f, -3.05f, 1.6f, 2.4f, 0.1f, escuro, false);
                    break;
                case TipoDeConstrucao.Tenda:
                    Telhado(5, 1.4f, 5, Cor("#C9B48A"));
                    var corpo = raiz.gameObject.AddComponent<BoxCollider>();
                    corpo.size = new Vector3(4, 3, 4);
                    corpo.center = new Vector3(0, 1.5f, 0);
                    break;
                case TipoDeConstrucao.Torre:
                    Caixa(0, 5, 0, 5, 10, 5, pedra);
                    Caixa(0, 10.4f, 0, 6, 0.8f, 6, escuro, false);
                    Telhado(5, 12.2f, 5, Cor("#6B3226"));
                    break;
                case TipoDeConstrucao.Muralha:
                    Caixa(0, 2.5f, 0, c.Tamanho, 5, 2, pedra);
                    for (float px = -c.Tamanho / 2 + 1; px < c.Tamanho / 2; px += 3) Caixa(px, 5.5f, 0, 1.5f, 1, 2, pedra, false);
                    break;
                case TipoDeConstrucao.EntradaDaMina:
                    Caixa(0, 2.4f, 0.4f, 6, 4.8f, 0.4f, preto);
                    Caixa(-3.4f, 2.7f, 0, 0.9f, 5.4f, 1.4f, madeira);
                    Caixa(3.4f, 2.7f, 0, 0.9f, 5.4f, 1.4f, madeira);
                    Caixa(0, 5.6f, 0, 8.4f, 0.9f, 1.6f, madeira, false);
                    break;
                case TipoDeConstrucao.Fogueira:
                    for (int i = 0; i < 8; i++)
                    {
                        var giro = Quaternion.Euler(0, i * 45, 0) * new Vector3(0, 0.2f, 1.1f);
                        Caixa(giro.x, giro.y, giro.z, 0.5f, 0.4f, 0.5f, pedra, false);
                    }
                    var fogo = new Material(Cor("#FF8A20"));
                    fogo.EnableKeyword("_EMISSION");
                    fogo.SetColor("_EmissionColor", new Color(2f, 0.8f, 0.2f));
                    Caixa(0, 0.6f, 0, 0.7f, 1, 0.7f, fogo, false).localRotation = Quaternion.Euler(0, 45, 0);
                    break;
            }
        }
    }
}
