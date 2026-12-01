using ALotOfDamage.UI;
using ALotOfDamage.Visual;
using UnityEngine;

namespace ALotOfDamage.World
{
    // Herói em sprite dentro da janela de inventário: uma cópia do herói ativo, num estúdio longe do mapa,
    // filmada por uma câmera própria numa textura. Arrastar gira o herói entre frente, lados e costas.
    // A câmera só liga com a janela aberta
    public class VitrineDoHeroi : MonoBehaviour
    {
        public HeroisDaCena herois;
        public JanelaDeInventario janela;
        public BrilhoDasArmas brilho;
        public Vector3 estudio = new Vector3(0, -500, 0);
        public float alturaDaCamera = 1.6f, distancia = 6f, campoDeVisao = 30f;

        Camera cameraDaVitrine;
        RenderTexture textura;
        GameObject copia;
        PersonagemEmSprite copiaSprite;
        PersonagemVisual copiaDe;
        int versaoCopiada = -1;
        float giro = 180;   // de frente para a câmera

        void Start()
        {
            textura = new RenderTexture(512, 768, 24) { name = "Vitrine do herói", filterMode = FilterMode.Point };
            var go = new GameObject("Câmera da vitrine");
            go.transform.SetParent(transform, false);
            cameraDaVitrine = go.AddComponent<Camera>();
            cameraDaVitrine.targetTexture = textura;
            cameraDaVitrine.clearFlags = CameraClearFlags.SolidColor;
            cameraDaVitrine.backgroundColor = Color.clear;   // fundo transparente: o herói aparece sobre o couro da janela
            // sem HDR a textura guarda a transparência (o formato HDR não tem canal alfa e o fundo saía como uma caixa clara)
            cameraDaVitrine.allowHDR = false;
            cameraDaVitrine.fieldOfView = campoDeVisao;
            cameraDaVitrine.nearClipPlane = 0.1f;
            cameraDaVitrine.farClipPlane = distancia + 3;
            cameraDaVitrine.transform.position = estudio + new Vector3(0, alturaDaCamera, -distancia);
            cameraDaVitrine.transform.LookAt(estudio + Vector3.up * alturaDaCamera);
            cameraDaVitrine.enabled = false;

            janela.TexturaDaVitrine = textura;
            janela.AoGirarVitrine += graus => giro += graus;
        }

        void Update()
        {
            bool aberta = janela.EstaAberta;
            cameraDaVitrine.enabled = aberta;
            if (!aberta) return;

            var ativo = HeroiAtivo();
            // copia de novo quando o herói ou a arma equipada mudam
            if (ativo != copiaDe || (brilho && brilho.Versao != versaoCopiada)) Copiar(ativo);
            if (copiaSprite) copiaSprite.OlharPara(Quaternion.Euler(0, giro, 0) * Vector3.forward);
        }

        PersonagemVisual HeroiAtivo()
        {
            foreach (var h in herois.herois) if (h && h.gameObject.activeInHierarchy) return h;
            return null;
        }

        // A cópia segue animada (parada, respirando) e olha para a câmera da vitrine
        void Copiar(PersonagemVisual heroi)
        {
            if (copia) Destroy(copia);
            copiaDe = heroi;
            if (!heroi) return;
            copia = Instantiate(heroi.gameObject, estudio, Quaternion.identity);
            copia.name = "Herói da vitrine";
            copia.transform.localScale = heroi.transform.lossyScale;
            copia.GetComponent<SpriteAnimado>().cameraAlvo = cameraDaVitrine;
            copiaSprite = copia.GetComponent<PersonagemEmSprite>();
            if (brilho)
            {
                brilho.AplicarEm(copia);
                versaoCopiada = brilho.Versao;
            }
        }

        void OnDestroy()
        {
            if (textura) textura.Release();
        }
    }
}
