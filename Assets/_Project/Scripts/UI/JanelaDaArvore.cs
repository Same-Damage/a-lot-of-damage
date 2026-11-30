using ALotOfDamage.Core;
using UnityEngine;
using UnityEngine.InputSystem;
using VContainer;

namespace ALotOfDamage.UI
{
    // Árvore de habilidades da classe: um cartão por habilidade, em ramos de 3 (inicial, degrau 1 e degrau 2).
    // O botão principal libera com pontos de nível ou equipa na casa do ramo; o menor troca a casa (1, 2 ou 3)
    public class JanelaDaArvore : JanelaDeCartoes
    {
        protected override string Titulo => "Árvore de Habilidades";
        protected override Key Tecla => Key.H;
        protected override IconeDoHud Icone => IconeDoHud.Arvore;
        protected override CategoriaDoMenu Categoria => CategoriaDoMenu.Poder;
        protected override int Ordem => 2;

        ArvoreDeHabilidades arvore;
        SituacaoDaArvore situacao;

        [Inject]
        public void Construir(ArvoreDeHabilidades arvore) => this.arvore = arvore;

        protected override int Cartoes => RegrasDaArvore.Da(Progresso.ClasseId).Count;
        protected override Sprite IconeDoCartao(int i) => SpriteDoIcone(IconesDoHud.DaHabilidade(RegrasDaArvore.Da(Progresso.ClasseId)[i].Habilidade.Tipo));

        protected override void AtualizarConteudo()
        {
            situacao = arvore.Consultar();
            base.AtualizarConteudo();
        }

        int CasaOnde(string id)
        {
            for (int c = 0; c < situacao.Equipadas.Count; c++) if (situacao.Equipadas[c].Id == id) return c;
            return -1;
        }

        protected override void Agir(int i)
        {
            var no = situacao.Nos[i];
            string id = no.Habilidade.Id;
            if (!arvore.Liberada(id))
            {
                if (arvore.Liberar(id)) faixa.Mostrar($"{no.Habilidade.Nome.ToUpperInvariant()} LIBERADA!", 1.5f);
                return;
            }
            if (CasaOnde(id) < 0 && arvore.Equipar(no.Ramo, id)) faixa.Mostrar($"{no.Habilidade.Nome} na casa {no.Ramo + 1}", 1.2f);
        }

        // Passa a habilidade para a próxima casa
        protected override void AgirExtra(int i)
        {
            var no = situacao.Nos[i];
            int casa = CasaOnde(no.Habilidade.Id);
            int proxima = (casa < 0 ? no.Ramo : casa + 1) % RegrasDaArvore.Casas;
            if (arvore.Equipar(proxima, no.Habilidade.Id)) faixa.Mostrar($"{no.Habilidade.Nome} na casa {proxima + 1}", 1.2f);
        }

        protected override string RotuloExtra(int i) => "Casa";

        static string Efeito(DefinicaoDeHabilidade h)
        {
            switch (h.Tipo)
            {
                case TipoDeHabilidade.Golpe: return $"Golpe de ×{h.Valor:0.#} do dano";
                case TipoDeHabilidade.ReforcoDeDano: return $"+{h.Valor * 100:0}% de dano por {h.Duracao:0} s";
                case TipoDeHabilidade.Critico: return $"+{h.Valor * 100:0}% de crítico por {h.Duracao:0} s · atordoa";
                case TipoDeHabilidade.GolpeDuplo: return $"+{h.Valor * 100:0}% de golpe duplo por {h.Duracao:0} s · sangra";
                default: return $"Veneno de ×{h.Valor:0.#} por segundo por {h.Duracao:0} s";
            }
        }

        string Requisito(NoDaArvore no)
        {
            switch (arvore.PodeLiberar(no.Habilidade.Id))
            {
                case ResultadoDaArvore.FaltaAnterior: return "Libere antes a habilidade de cima deste ramo";
                case ResultadoDaArvore.NivelBaixo: return $"Pede o nível {no.NivelMinimo} (você está no {situacao.Nivel})";
                case ResultadoDaArvore.SemPontos: return $"Pede {no.Pontos} ponto{(no.Pontos > 1 ? "s" : "")} (você tem {situacao.Pontos})";
                default: return $"Custa {no.Pontos} ponto{(no.Pontos > 1 ? "s" : "")} de habilidade";
            }
        }

        protected override void PreencherCartao(int i, Cartao c)
        {
            var no = situacao.Nos[i];
            var h = no.Habilidade;
            bool liberada = arvore.Liberada(h.Id);
            int casa = CasaOnde(h.Id);
            c.Titulo(h.Nome.ToUpperInvariant(), $"· ramo {no.Ramo + 1}" + (no.Degrau > 0 ? $" · degrau {no.Degrau}" : " · inicial"));
            c.Valor($"{Efeito(h)} · recarga {h.Recarga:0} s · custo {h.Custo:0}");
            c.BarraDoMarco(-1, "");
            if (!liberada)
            {
                bool pode = arvore.PodeLiberar(h.Id) == ResultadoDaArvore.Pode;
                c.Proximo(Requisito(no), pode);
                c.Acao("Liberar", pode);
                c.AcaoExtra("Casa", false);
                return;
            }
            if (casa >= 0) c.ProximoNeutro($"Equipada na casa {casa + 1}");
            else c.Proximo("Liberada · pronta para equipar", true);
            c.Acao(casa >= 0 ? "Equipada" : "Equipar", casa < 0);
            c.AcaoExtra("Casa", true);
        }

        protected override void PreencherDetalhe(int i, Detalhe d)
        {
            var no = situacao.Nos[i];
            var h = no.Habilidade;
            bool liberada = arvore.Liberada(h.Id);
            int casa = CasaOnde(h.Id);
            d.Nome(h.Nome.ToUpperInvariant(), Efeito(h));
            d.Atual("Herói", $"Nível {situacao.Nivel} · {situacao.Pontos} ponto{(situacao.Pontos == 1 ? "" : "s")} livre{(situacao.Pontos == 1 ? "" : "s")}\n" +
                             $"XP {FormatadorDeNumeros.Formatar(situacao.Experiencia - situacao.ExperienciaDoNivel)} / {FormatadorDeNumeros.Formatar(situacao.ExperienciaDoProximo - situacao.ExperienciaDoNivel)}");
            if (!liberada)
            {
                d.Proximo("Para liberar", Requisito(no));
                d.Custo(no.Pontos > 0 ? $"{no.Pontos} ponto{(no.Pontos > 1 ? "s" : "")} de habilidade" : null, IconeDoHud.Arvore);
                d.Acao("LIBERAR", arvore.PodeLiberar(h.Id) == ResultadoDaArvore.Pode);
                return;
            }
            d.Proximo("Na barra", casa >= 0 ? $"Casa {casa + 1} (tecla {casa + 1})" : $"Fora da barra · equipa na casa {no.Ramo + 1}");
            d.Custo(null);
            d.Acao(casa >= 0 ? "EQUIPADA" : "EQUIPAR", casa < 0);
        }
    }
}
