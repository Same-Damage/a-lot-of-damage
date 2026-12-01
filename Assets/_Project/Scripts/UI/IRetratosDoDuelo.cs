using ALotOfDamage.Core;
using UnityEngine;

namespace ALotOfDamage.UI
{
    // Quadros do herói de batalha (de lado, olhando para a direita) pelo visual em texto (RegrasDaConta.ParaTexto).
    // Quem desenha fica fora da UI (Combat), num componente ao lado da janela da arena.
    public interface IRetratosDoDuelo
    {
        Sprite Quadro(string aparencia, PoseDoSprite pose, int quadro);
        Sprite QuadroDoFollower(DefinicaoDeFollower follower, PoseDoSprite pose, int quadro);
        Sprite Cenario();   // DesenhosDaArena.Fundo com as cores do coliseu
    }
}
