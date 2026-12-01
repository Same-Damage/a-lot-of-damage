using ALotOfDamage.Core;
using UnityEngine;

namespace ALotOfDamage.UI
{
    // Uivo e rosnado de entrada do monstro (SonsDosMonstros, áudio em Resources/Monstros). Começa junto com a
    // transição de batalha, ainda no mapa, e atravessa a troca de cena; some sozinho quando o rosnado acaba
    public sealed class SomDeEntradaDoMonstro : MonoBehaviour
    {
        const float Volume = 0.8f;

        AudioSource uivo, rosnado;
        float inicio;

        // a trilha da arena fica mais baixa enquanto o monstro uiva e rosna
        public static bool Tocando { get; private set; }

        public static void Tocar(FormaDoMonstro forma)
        {
            var som = SonsDosMonstros.Do(forma);
            if (som == null) return;
            var clipDoUivo = Resources.Load<AudioClip>("Monstros/" + som.Uivo);
            if (!clipDoUivo) return;
            var go = new GameObject("Som de Entrada do Monstro");
            DontDestroyOnLoad(go);
            go.AddComponent<SomDeEntradaDoMonstro>().Comecar(clipDoUivo, Resources.Load<AudioClip>("Monstros/" + som.Rosnado));
        }

        void Comecar(AudioClip clipDoUivo, AudioClip clipDoRosnado)
        {
            uivo = gameObject.AddComponent<AudioSource>();
            uivo.playOnAwake = false;
            uivo.clip = clipDoUivo;
            uivo.volume = Volume;
            rosnado = gameObject.AddComponent<AudioSource>();
            rosnado.playOnAwake = false;
            rosnado.clip = clipDoRosnado;
            inicio = Time.unscaledTime;
            Tocando = true;
            uivo.Play();
        }

        void Update()
        {
            float t = Time.unscaledTime - inicio;
            float duracao = rosnado.clip ? rosnado.clip.length : 0;
            uivo.volume = Volume * SonsDosMonstros.VolumeDoUivo(t);
            if (rosnado.clip && !rosnado.isPlaying && t >= SonsDosMonstros.RosnadoEntraEm && t < SonsDosMonstros.FimDaEntrada(duracao)) rosnado.Play();
            rosnado.volume = Volume * SonsDosMonstros.VolumeDoRosnado(t, duracao);
            if (t >= SonsDosMonstros.FimDaEntrada(duracao) && t >= SonsDosMonstros.RosnadoEntraEm + SonsDosMonstros.UivoSomeEm)
                Destroy(gameObject);
        }

        void OnDestroy() => Tocando = false;
    }
}
