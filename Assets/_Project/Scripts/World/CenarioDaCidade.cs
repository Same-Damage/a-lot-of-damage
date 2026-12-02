using System.Collections.Generic;
using ALotOfDamage.Core;
using ALotOfDamage.Visual;
using UnityEngine;

namespace ALotOfDamage.World
{
    // Pixel art da cidade: cada parte da malha (ModeloDaCidade) ganha a textura do seu tipo na cor do material
    // (tijolo, telha, lajota, tábua, água...), e as árvores e arbustos são sprites que acompanham o giro da câmera e o vento
    [RequireComponent(typeof(MeshRenderer))]
    public class CenarioDaCidade : MonoBehaviour
    {
        public Material materialDosSprites;   // URP Lit com recorte por alfa
        public CameraIsometrica cameraIsometrica;
        public float raio = 30;
        public bool salaoDaTaverna;          // salão da taverna (ModeloDaTaverna): texturas dele e sem árvores

        readonly List<Object> criados = new List<Object>();
        SpritesDoCenario sprites;

        void Start()
        {
            var r = GetComponent<MeshRenderer>();
            var materiais = r.materials;   // cópias: os assets dos materiais ficam como estão
            var texturas = salaoDaTaverna ? ModeloDaTaverna.Texturas : ModeloDaCidade.Texturas;
            for (int i = 0; i < materiais.Length && i < texturas.Length; i++)
            {
                var cor = materiais[i].color;
                var paleta = Paletas.Criar(cor, cor, cor);
                var textura = MontadorDeAtlas.Ladrilho(TexturasEmPixels.Criar(texturas[i]), paleta, $"Cidade {i}");
                materiais[i].mainTexture = textura;
                materiais[i].color = Color.white;
                criados.Add(textura);
                criados.Add(materiais[i]);
            }
            r.sharedMaterials = materiais;
            if (salaoDaTaverna) return;

            sprites = new SpritesDoCenario(new VisualDaRegiao());
            int semente = 7;
            foreach (var item in ModeloDaCidade.Arvores(raio)) sprites.Adicionar(item, semente++);
            var malha = sprites.Criar();
            criados.Add(malha);
            criados.Add(sprites.Atlas);
            var material = new Material(materialDosSprites) { mainTexture = sprites.Atlas };
            criados.Add(material);
            var go = new GameObject("Arvores da Cidade", typeof(MeshFilter), typeof(MeshRenderer));
            go.transform.SetParent(transform, false);
            go.GetComponent<MeshFilter>().sharedMesh = malha;
            var mr = go.GetComponent<MeshRenderer>();
            mr.sharedMaterial = material;
            mr.receiveShadows = false;
            Atualizar();
        }

        void Update() => Atualizar();

        void Atualizar()
        {
            if (sprites == null) return;
            var olhar = cameraIsometrica ? cameraIsometrica.Orientacao : Camera.main ? Camera.main.transform.rotation : Quaternion.identity;
            sprites.Atualizar(Time.time, olhar, transform);
        }

        void OnDestroy()
        {
            foreach (var o in criados) if (o) Destroy(o);
        }
    }
}
