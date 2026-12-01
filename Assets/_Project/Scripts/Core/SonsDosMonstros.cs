using System;

namespace ALotOfDamage.Core
{
    // Sons de entrada do monstro (Resources/Monstros): o uivo começa com a transição de batalha e, perto do fim dele,
    // o rosnado entra por cima enquanto o uivo some
    public sealed class SomDeEntrada
    {
        public string Uivo { get; }
        public string Rosnado { get; }
        public SomDeEntrada(string uivo, string rosnado) { Uivo = uivo; Rosnado = rosnado; }
    }

    public static class SonsDosMonstros
    {
        public const float RosnadoEntraEm = 1.5f, UivoSomeEm = 1f, RosnadoSomeEm = 0.4f;

        public static SomDeEntrada Do(FormaDoMonstro forma) =>
            forma == FormaDoMonstro.Quadrupede ? new SomDeEntrada("lobo_uivo", "lobo_rosnado") : null;

        // Volume (0 a 1) do uivo t segundos depois de a luta começar: cheio até o rosnado entrar e some em 1 s
        public static float VolumeDoUivo(float t) =>
            t < 0 ? 0 : t < RosnadoEntraEm ? 1 : Math.Max(0, 1 - (t - RosnadoEntraEm) / UivoSomeEm);

        // Volume do rosnado: entra em 0,3 s no seu momento e some nos últimos 0,4 s dele
        public static float VolumeDoRosnado(float t, float duracaoDoRosnado)
        {
            float r = t - RosnadoEntraEm;
            if (r < 0 || r >= duracaoDoRosnado) return 0;
            return Math.Min(Math.Min(1, r / 0.3f), (duracaoDoRosnado - r) / RosnadoSomeEm);
        }

        // Volume da trilha da batalha: mais baixa contra monstro comum; contra quem tem som de entrada (o lobo)
        // mais alta, e abaixando um pouco só enquanto ele uiva e rosna
        public static float VolumeDaTrilha(FormaDoMonstro? forma, bool entradaTocando)
        {
            bool comEntrada = forma.HasValue && Do(forma.Value) != null;
            if (!comEntrada) return 0.36f;
            return entradaTocando ? 0.3f : 0.55f;
        }

        // A música volta quando o rosnado termina
        public static float FimDaEntrada(float duracaoDoRosnado) => RosnadoEntraEm + duracaoDoRosnado;
    }
}
