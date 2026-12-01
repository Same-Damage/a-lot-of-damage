using UnityEngine;

namespace ALotOfDamage.UI
{
    // Os níveis de texto da interface. Toda chamada ao KitDeInterface.Texto escolhe um deles;
    // a cor muda só com Com(...) e uma cor nomeada do TemaVisual.
    public sealed class EstiloDeTexto
    {
        public readonly int Tamanho;
        public readonly Color Cor;
        public readonly bool Negrito;
        // Distância da sombra em unidades de canvas; texto pequeno tem sombra menor para não borrar
        public readonly float Sombra;
        // Contorno em volta das letras, para números que passam por cima do cenário
        public readonly bool Contorno;
        // Títulos usam a fonte de título (Cinzel, versalete); o resto, a fonte do texto (EB Garamond)
        public readonly bool DeTitulo;

        EstiloDeTexto(int tamanho, Color cor, bool negrito, float sombra, bool contorno = false, bool deTitulo = false)
        {
            Tamanho = tamanho; Cor = cor; Negrito = negrito; Sombra = sombra; Contorno = contorno; DeTitulo = deTitulo;
        }

        public static readonly EstiloDeTexto Titulo = new EstiloDeTexto(34, TemaVisual.Texto, true, 2, deTitulo: true);
        public static readonly EstiloDeTexto Subtitulo = new EstiloDeTexto(28, TemaVisual.Ouro, true, 2, deTitulo: true);
        public static readonly EstiloDeTexto Corpo = new EstiloDeTexto(22, TemaVisual.Texto, false, 2);
        public static readonly EstiloDeTexto Legenda = new EstiloDeTexto(18, TemaVisual.Texto, false, 1);
        public static readonly EstiloDeTexto Numero = new EstiloDeTexto(24, TemaVisual.Texto, true, 2);

        // Casos especiais, com tamanho próprio
        public static readonly EstiloDeTexto Dano = new EstiloDeTexto(40, TemaVisual.Branco, true, 2, true);
        public static readonly EstiloDeTexto DanoDoDuelo = new EstiloDeTexto(30, TemaVisual.Branco, true, 2, true);
        public static readonly EstiloDeTexto Destaque = new EstiloDeTexto(44, TemaVisual.Ouro, true, 3, true, true);
        public static readonly EstiloDeTexto TituloDeTela = new EstiloDeTexto(80, TemaVisual.Ouro, true, 4, true, true);
        public static readonly EstiloDeTexto TituloDaAbertura = new EstiloDeTexto(96, TemaVisual.Ouro, true, 4, true, true);
        // Nome das abas do topo do menu
        public static readonly EstiloDeTexto Aba = new EstiloDeTexto(19, TemaVisual.Texto, false, 2, deTitulo: true);
        // Letra da grade do mapa dos blocos, em cada casa
        public static readonly EstiloDeTexto RotuloDoMapa = new EstiloDeTexto(13, TemaVisual.Texto, true, 1);
        // Selo de pendência e rótulo de tecla: bem pequenos
        public static readonly EstiloDeTexto Selo = new EstiloDeTexto(16, TemaVisual.Branco, true, 1);

        // Mesma letra com outra cor ou outro peso
        public EstiloDeTexto Com(Color? cor = null, bool? negrito = null) =>
            new EstiloDeTexto(Tamanho, cor ?? Cor, negrito ?? Negrito, Sombra, Contorno, DeTitulo);

        // Altura de uma linha deste texto, para ancorar
        public float Altura => Tamanho + 10;
    }
}
