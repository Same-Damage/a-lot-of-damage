using ALotOfDamage.Core;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ALotOfDamage.UI
{
    // Trilha da batalha (tambores, Resources/Musicas). Começa junto com a transição, ainda no mapa, para já tocar
    // quando a arena aparece, e atravessa a troca de cena; fica mais baixa enquanto o monstro uiva e rosna e
    // some sozinha quando o jogo sai da cena da batalha
    public sealed class TrilhaDaBatalha : MonoBehaviour
    {
        const string Arquivo = "Musicas/batalha_tambores";

        static TrilhaDaBatalha atual;

        AudioSource fonte;
        string cenaDaBatalha;
        FormaDoMonstro? forma;
        bool chegouNaBatalha, saindo;

        // forma do monstro da luta, quando se sabe (do mapa); o volume depende dela
        public static void Comecar(string cenaDaBatalha, FormaDoMonstro? forma = null)
        {
            if (atual) return;
            var clip = Resources.Load<AudioClip>(Arquivo);
            if (!clip) return;
            var go = new GameObject("Trilha da Batalha");
            DontDestroyOnLoad(go);
            atual = go.AddComponent<TrilhaDaBatalha>();
            atual.cenaDaBatalha = cenaDaBatalha;
            atual.forma = forma;
            atual.fonte = go.AddComponent<AudioSource>();
            atual.fonte.clip = clip;
            atual.fonte.loop = true;
            atual.fonte.volume = atual.Alvo();
            atual.fonte.Play();
        }

        float Alvo() => SonsDosMonstros.VolumeDaTrilha(forma, SomDeEntradaDoMonstro.Tocando);

        void Update()
        {
            bool naBatalha = SceneManager.GetActiveScene().name == cenaDaBatalha;
            if (naBatalha) chegouNaBatalha = true;
            else if (chegouNaBatalha) saindo = true;

            float alvo = saindo ? 0 : Alvo();
            fonte.volume = Mathf.MoveTowards(fonte.volume, alvo, Time.unscaledDeltaTime * (saindo ? 1.5f : 0.8f));
            if (saindo && fonte.volume <= 0) Destroy(gameObject);
        }

        void OnDestroy()
        {
            if (atual == this) atual = null;
        }
    }
}
