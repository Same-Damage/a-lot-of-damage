using System.Collections.Generic;
using ALotOfDamage.Core;
using ALotOfDamage.Infrastructure;
using ALotOfDamage.UI;
using UnityEngine;

namespace ALotOfDamage.Combat
{
    // Sons das habilidades na arena, gerados pelo SintetizadorChiptune uma vez e guardados para as próximas lutas.
    // A trilha é a TrilhaDaBatalha, que já vem tocando da transição; aberta direto, a arena começa a trilha aqui
    public class MusicaDaArena : MonoBehaviour
    {
        public float volumeDosSons = 0.7f;

        static readonly Dictionary<string, AudioClip> sons = new Dictionary<string, AudioClip>();

        AudioSource efeitos;

        void Awake()
        {
            efeitos = gameObject.AddComponent<AudioSource>();
            efeitos.playOnAwake = false;
            TrilhaDaBatalha.Comecar(FluxoDeEncontro.CenaDaBatalha);
        }

        public void Som(AnimacaoDeHabilidade animacao)
        {
            if (animacao == null) return;
            if (!sons.TryGetValue(animacao.Id, out var clip))
                sons[animacao.Id] = clip = Criar(animacao.Id, SintetizadorChiptune.Som(animacao));
            efeitos.PlayOneShot(clip, volumeDosSons);
        }

        static AudioClip Criar(string nome, float[] amostras)
        {
            var clip = AudioClip.Create(nome, amostras.Length, 1, SintetizadorChiptune.Taxa, false);
            clip.SetData(amostras, 0);
            clip.hideFlags = HideFlags.DontSave;
            return clip;
        }
    }
}
