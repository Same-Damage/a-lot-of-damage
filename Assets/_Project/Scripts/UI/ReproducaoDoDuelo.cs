using System;
using ALotOfDamage.Core;
using UnityEngine;
using UnityEngine.UI;

namespace ALotOfDamage.UI
{
    // Reproduz na janela da arena o registro da luta que o servidor simulou: os dois heróis frente a frente,
    // barras de vida, números de dano e o nome de cada habilidade. Acelera e pula.
    public class ReproducaoDoDuelo
    {
        const int Numeros = 10;
        const float VidaDoNumero = 0.9f, TempoDoNome = 1.1f, Pausa = 3f, TempoDoGolpe = 0.3f, TempoDoDano = 0.15f;
        static readonly Color CorDoDesafiante = TemaVisual.Desafiante, CorDoDefensor = TemaVisual.Defensor;

        readonly IRetratosDoDuelo retratos;
        readonly Func<string, DefinicaoDeFollower> follower;
        readonly Image[] followers = new Image[2];
        readonly DefinicaoDeFollower[] doLado = new DefinicaoDeFollower[2];
        readonly float[] followerAte = new float[2];
        readonly Sprite[] followerMostrado = new Sprite[2];
        readonly Image[] herois = new Image[2];
        readonly Barra[] vidas = new Barra[2];
        readonly Text[] nomes = new Text[2], textosDaVida = new Text[2], habilidades = new Text[2];
        readonly Text[] numeros = new Text[Numeros];
        readonly float[] nascidoEm = new float[Numeros];
        readonly int[] ladoDoNumero = new int[Numeros];
        readonly float[] golpeAte = new float[2], danoAte = new float[2], nomeAte = new float[2];
        readonly Sprite[] mostrado = new Sprite[2];
        readonly Text relogio, fim, botaoVelocidade;
        readonly RectTransform raiz;

        ResultadoDaArena resultado;
        long cristais;
        float tempo;
        int proximo, proximoNumero, segundoMostrado = -1, velocidade = 1;
        readonly double[] vidaMostrada = new double[2];

        public bool Ativa => resultado != null;

        public ReproducaoDoDuelo(RectTransform pai, IRetratosDoDuelo retratos, Func<string, DefinicaoDeFollower> follower)
        {
            this.retratos = retratos;
            this.follower = follower;
            raiz = KitDeInterface.Novo("Reprodução do duelo", pai);
            KitDeInterface.Esticar(raiz);
            // o coliseu ocupa a janela abaixo do título, e uma faixa escura deixa nomes e vidas legíveis
            var cenario = KitDeInterface.Painel("Cenário", raiz, Color.white, false);
            var rc = (RectTransform)cenario.transform;
            KitDeInterface.Esticar(rc);
            rc.offsetMin = new Vector2(14, 14);
            rc.offsetMax = new Vector2(-14, -80);
            cenario.sprite = retratos?.Cenario();
            cenario.enabled = cenario.sprite != null;
            var faixa = KitDeInterface.Painel("Faixa", raiz, TemaVisual.Cor(PaletaDoJogo.Sombra, 0.62f), false);
            KitDeInterface.Ancorar((RectTransform)faixa.transform, new Vector2(0.5f, 1), new Vector2(0, -80), new Vector2(1152, 186));
            for (int i = 0; i < 2; i++)
            {
                float x = i == 0 ? -300 : 300;
                followers[i] = KitDeInterface.Painel($"Follower {i}", raiz, Color.white, false);
                followers[i].preserveAspect = true;
                var rf = (RectTransform)followers[i].transform;
                KitDeInterface.Ancorar(rf, new Vector2(0.5f, 0.5f), new Vector2(i == 0 ? -470 : 470, -100), new Vector2(190, 190));
                if (i == 1) rf.localScale = new Vector3(-1, 1, 1);
                herois[i] = KitDeInterface.Painel($"Herói {i}", raiz, Color.white, false);
                herois[i].preserveAspect = true;
                var rt = (RectTransform)herois[i].transform;
                KitDeInterface.Ancorar(rt, new Vector2(0.5f, 0.5f), new Vector2(x, -40), new Vector2(300, 300));
                if (i == 1) rt.localScale = new Vector3(-1, 1, 1);

                nomes[i] = KitDeInterface.Texto("Nome", raiz, EstiloDeTexto.Subtitulo.Com(i == 0 ? CorDoDesafiante : CorDoDefensor), TextAnchor.MiddleCenter);
                nomes[i].supportRichText = false;
                KitDeInterface.Ancorar((RectTransform)nomes[i].transform, new Vector2(0.5f, 1), new Vector2(x, -150), new Vector2(460, 40));
                vidas[i] = KitDeInterface.NovaBarra("Vida", raiz, TemaVisual.Vida);
                KitDeInterface.Ancorar(vidas[i].Rect, new Vector2(0.5f, 1), new Vector2(x, -192), new Vector2(420, 30));
                textosDaVida[i] = KitDeInterface.Texto("Vida", raiz, EstiloDeTexto.Corpo, TextAnchor.MiddleCenter);
                KitDeInterface.Ancorar((RectTransform)textosDaVida[i].transform, new Vector2(0.5f, 1), new Vector2(x, -192), new Vector2(420, 30));
                habilidades[i] = KitDeInterface.Texto("Habilidade", raiz, EstiloDeTexto.Subtitulo, TextAnchor.MiddleCenter);
                KitDeInterface.Ancorar((RectTransform)habilidades[i].transform, new Vector2(0.5f, 1), new Vector2(x, -240), new Vector2(460, 44));
            }
            for (int i = 0; i < Numeros; i++)
            {
                numeros[i] = KitDeInterface.Texto("Dano", raiz, EstiloDeTexto.Subtitulo.Com(TemaVisual.Branco), TextAnchor.MiddleCenter);
                KitDeInterface.Ancorar((RectTransform)numeros[i].transform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(320, 44));
                numeros[i].gameObject.SetActive(false);
            }
            relogio = KitDeInterface.Texto("Relógio", raiz, EstiloDeTexto.Dano.Com(TemaVisual.Ouro), TextAnchor.MiddleCenter);
            KitDeInterface.Ancorar((RectTransform)relogio.transform, new Vector2(0.5f, 1), new Vector2(0, -180), new Vector2(200, 60));
            fim = KitDeInterface.Texto("Fim", raiz, EstiloDeTexto.Dano.Com(TemaVisual.Ouro), TextAnchor.MiddleCenter);
            KitDeInterface.Ancorar((RectTransform)fim.transform, new Vector2(0.5f, 0), new Vector2(0, 110), new Vector2(1000, 60));

            var acelerar = KitDeInterface.Botao("Acelerar", raiz, "Velocidade ×1", Acelerar, EstiloDeTexto.Corpo);
            KitDeInterface.Ancorar((RectTransform)acelerar.transform, new Vector2(0.5f, 0), new Vector2(-150, 34), new Vector2(260, 56));
            botaoVelocidade = acelerar.GetComponentInChildren<Text>();
            var pular = KitDeInterface.Botao("Pular", raiz, "Pular", Pular, EstiloDeTexto.Corpo);
            KitDeInterface.Ancorar((RectTransform)pular.transform, new Vector2(0.5f, 0), new Vector2(150, 34), new Vector2(260, 56));
            raiz.gameObject.SetActive(false);
        }

        public void Iniciar(ResultadoDaArena r, long cristaisDaVitoria)
        {
            resultado = r;
            cristais = cristaisDaVitoria;
            tempo = 0;
            proximo = 0;
            segundoMostrado = -1;
            fim.text = "";
            var d = r.Duelo;
            for (int i = 0; i < 2; i++)
            {
                var l = i == 0 ? d.Desafiante : d.Defensor;
                nomes[i].text = string.IsNullOrEmpty(l.Nome) ? "Sem nome" : l.Nome;
                vidaMostrada[i] = -1;
                golpeAte[i] = danoAte[i] = nomeAte[i] = -1;
                habilidades[i].text = "";
                mostrado[i] = null;
                followerMostrado[i] = null;
                followerAte[i] = -1;
                doLado[i] = string.IsNullOrEmpty(l.FollowerId) ? null : follower?.Invoke(l.FollowerId);
                followers[i].enabled = false;
                MostrarVida(i, l.Vida);
            }
            foreach (var n in numeros) n.gameObject.SetActive(false);
            raiz.gameObject.SetActive(true);
        }

        void Acelerar()
        {
            velocidade = velocidade == 1 ? 2 : velocidade == 2 ? 4 : 1;
            botaoVelocidade.text = $"Velocidade ×{velocidade}";
        }

        void Pular()
        {
            if (resultado == null) return;
            tempo = Mathf.Max(tempo, resultado.Duelo.Duracao);
        }

        // Devolve false quando a reprodução acabou e a janela pode voltar à lista
        public bool Atualizar(float dt)
        {
            if (resultado == null) return false;
            var d = resultado.Duelo;
            tempo += dt * velocidade;
            while (proximo < d.Lances.Count && d.Lances[proximo].Tempo <= tempo) Aplicar(d.Lances[proximo++]);

            int segundo = Mathf.CeilToInt(Mathf.Max(0, Mathf.Min(tempo, d.Duracao)));
            if (segundo != segundoMostrado) { segundoMostrado = segundo; relogio.text = $"{segundo / 60}:{segundo % 60:00}"; }

            for (int i = 0; i < 2; i++)
            {
                var pose = tempo < danoAte[i] ? PoseDoSprite.Dano : tempo < golpeAte[i] ? PoseDoSprite.Golpe : PoseDoSprite.Parado;
                int quadro = pose == PoseDoSprite.Golpe ? (int)((golpeAte[i] - tempo) / TempoDoGolpe * 3) : (int)(tempo * 2);
                var s = retratos?.Quadro(Aparencia(i), pose, Mathf.Max(0, quadro));
                if (s != mostrado[i]) { mostrado[i] = s; herois[i].sprite = s; herois[i].enabled = s != null; }
                if (doLado[i] != null)
                {
                    var pf = tempo < followerAte[i] ? PoseDoSprite.Golpe : DesenhosDeFollower.Voa(doLado[i].Familia) ? PoseDoSprite.Andar : PoseDoSprite.Parado;
                    var sf = retratos?.QuadroDoFollower(doLado[i], pf, pf == PoseDoSprite.Golpe ? (int)((followerAte[i] - tempo) / TempoDoGolpe * 3) : (int)(tempo * 4));
                    if (sf != followerMostrado[i]) { followerMostrado[i] = sf; followers[i].sprite = sf; followers[i].enabled = sf != null; }
                }
                if (nomeAte[i] >= 0 && tempo > nomeAte[i]) { nomeAte[i] = -1; habilidades[i].text = ""; }
            }
            for (int i = 0; i < Numeros; i++)
            {
                if (!numeros[i].gameObject.activeSelf) continue;
                float idade = tempo - nascidoEm[i];
                if (idade > VidaDoNumero) { numeros[i].gameObject.SetActive(false); continue; }
                var rt = (RectTransform)numeros[i].transform;
                rt.anchoredPosition = new Vector2((ladoDoNumero[i] == 1 ? 300 : -300) + (i % 5 - 2) * 70, (i % 2) * 36 + idade * 110);
            }

            if (tempo < d.Duracao) return true;
            if (fim.text == "")
            {
                bool tempoEsgotado = vidaMostrada[0] > 0 && vidaMostrada[1] > 0;
                fim.text = resultado.Venceu ? $"VITÓRIA!  +{resultado.PontosGanhos} pontos  +{cristais} cristais"
                    : tempoEsgotado ? "Tempo esgotado: o defensor vence. Nenhum ponto perdido." : "Derrota. Nenhum ponto perdido.";
            }
            if (tempo < d.Duracao + Pausa * velocidade) return true;
            resultado = null;
            raiz.gameObject.SetActive(false);
            return false;
        }

        string Aparencia(int lado) => lado == 0 ? resultado.Duelo.Desafiante.Aparencia : resultado.Duelo.Defensor.Aparencia;

        void Aplicar(LanceDoDuelo l)
        {
            int alvo = 1 - l.Lado;
            MostrarVida(alvo, l.VidaDoAlvo);
            if (l.Tipo == TipoDeLance.Ataque || l.Tipo == TipoDeLance.Habilidade || l.Tipo == TipoDeLance.Ultimate) golpeAte[l.Lado] = l.Tempo + TempoDoGolpe;
            if (l.Tipo == TipoDeLance.Follower || l.Tipo == TipoDeLance.HabilidadeDoFollower) followerAte[l.Lado] = l.Tempo + TempoDoGolpe;
            if (l.Dano > 0) danoAte[alvo] = l.Tempo + TempoDoDano;
            if (l.Tipo == TipoDeLance.Habilidade || l.Tipo == TipoDeLance.Ultimate || l.Tipo == TipoDeLance.HabilidadeDoFollower)
            {
                habilidades[l.Lado].text = l.Tipo == TipoDeLance.Ultimate ? l.Nome.ToUpperInvariant() + "!" : l.Nome;
                habilidades[l.Lado].color = l.Tipo == TipoDeLance.Ultimate ? TemaVisual.Ultimate : TemaVisual.Ouro;
                nomeAte[l.Lado] = l.Tempo + TempoDoNome;
            }
            if (l.Dano <= 0) return;
            int k = proximoNumero++ % Numeros;
            var n = numeros[k];
            n.text = l.Critico ? FormatadorDeNumeros.Formatar(l.Dano) + "!" : FormatadorDeNumeros.Formatar(l.Dano);
            n.fontSize = l.Tipo == TipoDeLance.Ultimate ? 44 : l.Critico ? 38 : 30;
            n.color = l.Tipo == TipoDeLance.Veneno ? TemaVisual.Veneno : l.Tipo == TipoDeLance.Ultimate ? TemaVisual.Ultimate
                : l.Critico ? TemaVisual.Critico : l.Tipo == TipoDeLance.Follower || l.Tipo == TipoDeLance.HabilidadeDoFollower ? TemaVisual.GolpeDoFollower : TemaVisual.Branco;
            nascidoEm[k] = l.Tempo;
            ladoDoNumero[k] = alvo;
            n.gameObject.SetActive(true);
        }

        void MostrarVida(int lado, double vida)
        {
            if (vida == vidaMostrada[lado]) return;
            vidaMostrada[lado] = vida;
            double max = lado == 0 ? resultado.Duelo.Desafiante.Vida : resultado.Duelo.Defensor.Vida;
            vidas[lado].Definir(max <= 0 ? 0 : (float)(vida / max));
            textosDaVida[lado].text = $"{FormatadorDeNumeros.Formatar(vida)} / {FormatadorDeNumeros.Formatar(max)}";
        }
    }
}
