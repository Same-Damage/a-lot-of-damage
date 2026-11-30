using System.Collections.Generic;
using ALotOfDamage.Core;
using UnityEngine;

namespace ALotOfDamage.Combat
{
    // Trilha chiptune da arena (e a do chefe, mais intensa a cada fase) e os sons das habilidades,
    // gerados pelo SintetizadorChiptune uma vez e guardados para as próximas lutas
    public class MusicaDaArena : MonoBehaviour
    {
        public float volumeDaMusica = 0.32f;
        public float volumeDosSons = 0.7f;

        static AudioClip arena;
        static readonly AudioClip[] chefe = new AudioClip[RegrasDasFasesDoChefe.Fases];
        static readonly Dictionary<string, AudioClip> sons = new Dictionary<string, AudioClip>();

        AudioSource musica, efeitos;

        void Awake()
        {
            musica = gameObject.AddComponent<AudioSource>();
            musica.loop = true;
            musica.playOnAwake = false;
            musica.volume = volumeDaMusica;
            efeitos = gameObject.AddComponent<AudioSource>();
            efeitos.playOnAwake = false;
        }

        public void Tocar(bool doChefe)
        {
            var clip = doChefe ? Chefe(0) : arena ??= Criar("arena", SintetizadorChiptune.Musica(false));
            if (musica.clip == clip && musica.isPlaying) return;
            musica.clip = clip;
            musica.Play();
        }

        // Troca para a versão da fase continuando no mesmo ponto do compasso
        public void Fase(int fase)
        {
            var clip = Chefe(fase);
            if (musica.clip == clip) return;
            float onde = musica.clip ? (float)musica.timeSamples / musica.clip.samples : 0;
            musica.clip = clip;
            musica.timeSamples = Mathf.Clamp((int)(onde * clip.samples), 0, clip.samples - 1);
            musica.Play();
        }

        public void Som(AnimacaoDeHabilidade animacao)
        {
            if (animacao == null) return;
            if (!sons.TryGetValue(animacao.Id, out var clip))
                sons[animacao.Id] = clip = Criar(animacao.Id, SintetizadorChiptune.Som(animacao));
            efeitos.PlayOneShot(clip, volumeDosSons);
        }

        static AudioClip Chefe(int fase) => chefe[fase] ??= Criar("chefe" + fase, SintetizadorChiptune.Musica(true, fase));

        static AudioClip Criar(string nome, float[] amostras)
        {
            var clip = AudioClip.Create(nome, amostras.Length, 1, SintetizadorChiptune.Taxa, false);
            clip.SetData(amostras, 0);
            clip.hideFlags = HideFlags.DontSave;
            return clip;
        }
    }
}
