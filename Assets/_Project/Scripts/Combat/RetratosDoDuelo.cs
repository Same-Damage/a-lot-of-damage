using System.Collections.Generic;
using ALotOfDamage.Core;
using ALotOfDamage.UI;
using ALotOfDamage.Visual;
using UnityEngine;

namespace ALotOfDamage.Combat
{
    // Sprites de batalha dos heróis para a reprodução do duelo da arena, guardados por visual e pose
    public class RetratosDoDuelo : MonoBehaviour, IRetratosDoDuelo
    {
        static readonly Color Metal = new Color(0.72f, 0.75f, 0.8f);
        readonly Dictionary<(string, PoseDoSprite, int), Sprite> guardados = new Dictionary<(string, PoseDoSprite, int), Sprite>();
        readonly Dictionary<(string, PoseDoSprite, int), Sprite> followers = new Dictionary<(string, PoseDoSprite, int), Sprite>();
        Sprite cenario;

        // pedra quente, céu de entardecer, areia, estandarte vermelho, público na penumbra e fogo das tochas
        static Color[] PaletaDoColiseu()
        {
            var p = Paletas.Criar(SpriteDeDesenho.Hex(0x847468), SpriteDeDesenho.Hex(0x463468), SpriteDeDesenho.Hex(0x241C28),
                SpriteDeDesenho.Hex(0xD6B278), SpriteDeDesenho.Hex(0x962428), SpriteDeDesenho.Hex(0x464852), SpriteDeDesenho.Hex(0xFF8C32));
            p[Tons.Contorno] = SpriteDeDesenho.Hex(0x16101C);
            p[Tons.SegundaSombra] = SpriteDeDesenho.Hex(0x2A1E46);
            return p;
        }

        public Sprite Cenario() => cenario ? cenario : cenario = SpriteDeDesenho.Criar(DesenhosDaArena.Fundo(), PaletaDoColiseu());

        public Sprite QuadroDoFollower(DefinicaoDeFollower f, PoseDoSprite pose, int quadro)
        {
            if (f == null) return null;
            quadro %= RegrasDoSprite.Quadros(pose);
            if (followers.TryGetValue((f.Id, pose, quadro), out var s)) return s;
            s = SpriteDeDesenho.Criar(DesenhosDeBatalha.Follower(f.Familia, pose, quadro), Paletas.DoFollower(f), false);
            followers[(f.Id, pose, quadro)] = s;
            return s;
        }

        public Sprite Quadro(string aparencia, PoseDoSprite pose, int quadro)
        {
            aparencia = aparencia ?? "";
            quadro %= RegrasDoSprite.Quadros(pose);
            if (guardados.TryGetValue((aparencia, pose, quadro), out var s)) return s;
            var (classe, escolhida) = RegrasDaConta.DeTexto(aparencia);
            var a = RegrasDaConta.Aparencia(aparencia, classe, escolhida);
            s = SpriteDeDesenho.Criar(DesenhosDeBatalha.Heroi(a, true, pose, quadro), Paletas.DoHeroi(a, Metal), false);
            guardados[(aparencia, pose, quadro)] = s;
            return s;
        }
    }
}
