using System.Collections.Generic;
using System.Linq;
using ALotOfDamage.Core;
using NUnit.Framework;

namespace ALotOfDamage.Testes.EditMode
{
    public class MissoesEDueloTestes
    {
        static readonly DefinicaoDeMissaoDiaria Vencer = new DefinicaoDeMissaoDiaria
            { Id = "vencer", Npc = "Capitã Marina", Tipo = TipoDeMissaoDiaria.VencerMonstros, Meta = 20, Cristais = 15, VitoriasDeOuro = 10 };

        static readonly DefinicaoDeMissaoDiaria Colher = new DefinicaoDeMissaoDiaria
            { Id = "colher", Npc = "Alquimista Vex", Tipo = TipoDeMissaoDiaria.ColetarRecursos, Meta = 3, Cristais = 10, VitoriasDeOuro = 5 };

        const long Dia = 86400;

        // ---------- missões diárias ----------

        [Test]
        public void Dia_conta_em_utc_a_partir_da_meia_noite()
        {
            Assert.AreEqual(RegrasDasMissoesDiarias.Dia(10 * Dia), RegrasDasMissoesDiarias.Dia(10 * Dia + Dia - 1));
            Assert.AreEqual(RegrasDasMissoesDiarias.Dia(10 * Dia) + 1, RegrasDasMissoesDiarias.Dia(11 * Dia));
        }

        [Test]
        public void So_conta_o_que_foi_feito_depois_que_o_dia_comecou()
        {
            var p = new Progresso();
            for (int i = 0; i < 5; i++) p.RegistrarVitoria(null, null);
            RegrasDasMissoesDiarias.Renovar(p, 100);
            for (int i = 0; i < 7; i++) p.RegistrarVitoria(null, null);
            Assert.AreEqual(7, RegrasDasMissoesDiarias.Feito(p, Vencer));
            Assert.IsFalse(RegrasDasMissoesDiarias.Pronta(p, Vencer));
            for (int i = 0; i < 13; i++) p.RegistrarVitoria(null, null);
            Assert.AreEqual(Vencer.Meta, RegrasDasMissoesDiarias.Feito(p, Vencer), "passa da meta mas mostra a meta");
            Assert.IsTrue(RegrasDasMissoesDiarias.Pronta(p, Vencer));
        }

        [Test]
        public void Dia_novo_zera_o_andamento_e_as_coletas()
        {
            var p = new Progresso();
            RegrasDasMissoesDiarias.Renovar(p, 100);
            p.ContarColeta(); p.ContarColeta(); p.ContarColeta();
            p.MarcarMissaoDiaria("colher");
            Assert.IsTrue(p.MissaoDiariaColetada("colher"));
            Assert.IsFalse(RegrasDasMissoesDiarias.Renovar(p, 100), "mesmo dia não renova");
            Assert.IsTrue(RegrasDasMissoesDiarias.Renovar(p, 101));
            Assert.IsFalse(p.MissaoDiariaColetada("colher"));
            Assert.AreEqual(0, RegrasDasMissoesDiarias.Feito(p, Colher));
        }

        [Test]
        public void Missoes_do_dia_passam_pelo_save()
        {
            var p = new Progresso();
            RegrasDasMissoesDiarias.Renovar(p, 200);
            p.RegistrarVitoria(null, null);
            p.MarcarMissaoDiaria("vencer");
            var q = Progresso.Importar(p.Exportar());
            Assert.AreEqual(200, q.DiaDasMissoes);
            Assert.IsTrue(q.MissaoDiariaColetada("vencer"));
            Assert.AreEqual(1, RegrasDasMissoesDiarias.Feito(q, Vencer));
        }

        // ---------- duelo ao vivo ----------

        [Test]
        public void Duelo_so_comeca_quando_os_dois_se_desafiam()
        {
            Assert.IsTrue(RegrasDoDuelo.Pareados("a", "b", "b", "a"));
            Assert.IsFalse(RegrasDoDuelo.Pareados("a", "b", "b", ""));
            Assert.IsFalse(RegrasDoDuelo.Pareados("a", "b", "b", "c"));
            Assert.IsFalse(RegrasDoDuelo.Pareados("a", "", "", "a"));
        }

        [Test]
        public void Os_dois_lados_calculam_o_mesmo_inicio_com_contagem()
        {
            double inicio = RegrasDoDuelo.Inicio(100.5, 102);
            Assert.AreEqual(inicio, RegrasDoDuelo.Inicio(102, 100.5));
            Assert.AreEqual(102 + RegrasDoDuelo.SegundosDeContagem, inicio, 1e-9);
            Assert.AreEqual(FaseDoDuelo.Contagem, RegrasDoDuelo.Fase(inicio - 1, inicio));
            Assert.AreEqual(FaseDoDuelo.Lutando, RegrasDoDuelo.Fase(inicio + 1, inicio));
            Assert.AreEqual(FaseDoDuelo.Terminado, RegrasDoDuelo.Fase(inicio + RegrasDoDuelo.SegundosDeLuta, inicio));
        }

        [Test]
        public void Combo_vale_mais_pontos_ate_um_teto()
        {
            Assert.Less(RegrasDoDuelo.PontosDoClique(0), RegrasDoDuelo.PontosDoClique(30));
            Assert.AreEqual(RegrasDoDuelo.PontosDoClique(500), RegrasDoDuelo.PontosDoClique(5000));
        }

        [Test]
        public void Placar_impossivel_conta_como_zero()
        {
            long teto = RegrasDoDuelo.PontosMaximos;
            Assert.AreEqual(ResultadoDoDuelo.Vitoria, RegrasDoDuelo.Resultado(500, 300));
            Assert.AreEqual(ResultadoDoDuelo.Derrota, RegrasDoDuelo.Resultado(300, 500));
            Assert.AreEqual(ResultadoDoDuelo.Empate, RegrasDoDuelo.Resultado(300, 300));
            Assert.AreEqual(ResultadoDoDuelo.Vitoria, RegrasDoDuelo.Resultado(10, teto + 1), "o outro mandou um placar impossível");
            Assert.LessOrEqual(RegrasDoDuelo.PontosDoClique(int.MaxValue) * RegrasDoDuelo.CliquesPorSegundo * RegrasDoDuelo.SegundosDeLuta, teto);
        }

        [Test]
        public void Vitorias_em_duelo_ficam_no_progresso()
        {
            var p = new Progresso();
            p.ContarDuelo(ResultadoDoDuelo.Vitoria);
            p.ContarDuelo(ResultadoDoDuelo.Derrota);
            p.ContarDuelo(ResultadoDoDuelo.Vitoria);
            Assert.AreEqual(2, p.DuelosVencidos);
            Assert.AreEqual(3, p.DuelosDisputados);
            Assert.AreEqual(2, Progresso.Importar(p.Exportar()).DuelosVencidos);
        }
    }
}
