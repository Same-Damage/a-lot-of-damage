using ALotOfDamage.Core;
using NUnit.Framework;

namespace ALotOfDamage.Testes
{
    public class XadrezTestes
    {
        static PartidaDeXadrez Jogada(params string[] lances)
        {
            var p = new PartidaDeXadrez();
            foreach (var l in lances) Assert.IsTrue(p.Jogar(l), l);
            return p;
        }

        [Test]
        public void Abertura_tem_vinte_lances()
        {
            Assert.AreEqual(20, new PartidaDeXadrez().LancesValidos().Count);
        }

        [Test]
        public void Perft_da_posicao_inicial_confere()
        {
            Assert.AreEqual(400, ContarFolhas(new string[0], 2));
            Assert.AreEqual(8902, ContarFolhas(new string[0], 3));
        }

        [Test]
        public void Perft_da_kiwipete_confere()
        {
            // posição clássica com roques, en passant e promoções
            const string kiwipete = "r3k2r/p1ppqpb1/bn2pnp1/3PN3/1p2P3/2N2Q1p/PPPBBPPP/R3K2R w KQkq - 0 1";
            Assert.AreEqual(48, PartidaDeXadrez.DeFen(kiwipete).LancesValidos().Count);
            Assert.AreEqual(2039, ContarFolhasDeFen(kiwipete, new string[0], 2));
        }

        static long ContarFolhas(string[] feitos, int prof) => ContarFolhasDeFen(null, feitos, prof);

        static long ContarFolhasDeFen(string fen, string[] feitos, int prof)
        {
            var p = fen == null ? new PartidaDeXadrez() : PartidaDeXadrez.DeFen(fen);
            foreach (var f in feitos) p.Jogar(f);
            if (prof == 0) return 1;
            long total = 0;
            foreach (var l in p.LancesValidos())
            {
                var seguintes = new string[feitos.Length + 1];
                feitos.CopyTo(seguintes, 0);
                seguintes[feitos.Length] = l.ToString();
                total += prof == 1 ? 1 : ContarFolhasDeFen(fen, seguintes, prof - 1);
            }
            return total;
        }

        [Test]
        public void Lance_ilegal_e_recusado()
        {
            var p = new PartidaDeXadrez();
            Assert.IsFalse(p.Jogar("e2e5"));
            Assert.IsFalse(p.Jogar("e7e5"), "não é a vez das pretas");
            Assert.IsFalse(p.Jogar("xx"));
        }

        [Test]
        public void Mate_do_pastor()
        {
            var p = Jogada("e2e4", "e7e5", "f1c4", "b8c6", "d1h5", "g8f6", "h5f7");
            Assert.AreEqual(FimDoXadrez.XequeMate, p.Fim);
            Assert.AreEqual(CorNoXadrez.Brancas, p.Vencedor);
            Assert.AreEqual("Qxf7#", p.Notacao[6]);
            Assert.IsEmpty(p.LancesValidos());
        }

        [Test]
        public void Roque_curto_move_a_torre_e_se_anota()
        {
            var p = Jogada("e2e4", "e7e5", "g1f3", "b8c6", "f1c4", "g8f6", "e1g1");
            Assert.AreEqual(PecaDeXadrez.Rei, p.Peca(LanceDeXadrez.Casa("g1")));
            Assert.AreEqual(PecaDeXadrez.Torre, p.Peca(LanceDeXadrez.Casa("f1")));
            Assert.AreEqual("O-O", p.Notacao[6]);
        }

        [Test]
        public void Sem_roque_atravessando_xeque_nem_depois_de_mover_o_rei()
        {
            var atravessando = PartidaDeXadrez.DeFen("4k3/8/8/8/8/8/5r2/4K2R w K - 0 1");
            Assert.IsFalse(atravessando.Valido(new LanceDeXadrez(LanceDeXadrez.Casa("e1"), LanceDeXadrez.Casa("g1"))));
            var p = Jogada("e2e4", "e7e5", "g1f3", "b8c6", "f1c4", "g8f6", "e1e2", "a7a6", "e2e1", "a6a5");
            Assert.IsFalse(p.Jogar("e1g1"));
        }

        [Test]
        public void En_passant_so_no_lance_seguinte()
        {
            var p = Jogada("e2e4", "a7a6", "e4e5", "d7d5");
            Assert.IsTrue(p.Jogar("e5d6"));
            Assert.AreEqual(PecaDeXadrez.Nada, p.Peca(LanceDeXadrez.Casa("d5")));
            Assert.AreEqual("exd6", p.Notacao[4]);

            var tarde = Jogada("e2e4", "a7a6", "e4e5", "d7d5", "h2h3", "h7h6");
            Assert.IsFalse(tarde.Jogar("e5d6"));
        }

        [Test]
        public void Promocao_escolhida_e_dama_por_padrao()
        {
            var p = PartidaDeXadrez.DeFen("8/P6k/8/8/8/8/8/K7 w - - 0 1");
            Assert.IsTrue(p.Jogar("a7a8n"));
            Assert.AreEqual(PecaDeXadrez.Cavalo, p.Peca(LanceDeXadrez.Casa("a8")));
            var q = PartidaDeXadrez.DeFen("8/P6k/8/8/8/8/8/K7 w - - 0 1");
            Assert.IsTrue(q.Jogar("a7a8"));
            Assert.AreEqual(PecaDeXadrez.Dama, q.Peca(LanceDeXadrez.Casa("a8")));
            Assert.AreEqual("a8=Q", q.Notacao[0]);
        }

        [Test]
        public void Peca_cravada_nao_sai_da_frente_do_rei()
        {
            var p = PartidaDeXadrez.DeFen("4r1k1/8/8/8/8/8/4N3/4K3 w - - 0 1");
            Assert.IsEmpty(p.LancesValidosDe(LanceDeXadrez.Casa("e2")));
        }

        [Test]
        public void Afogamento_empata()
        {
            var p = PartidaDeXadrez.DeFen("7k/8/6QK/8/8/8/8/8 w - - 0 1");
            Assert.IsTrue(p.Jogar("g6f7"));
            Assert.AreEqual(FimDoXadrez.Afogamento, p.Fim);
            Assert.IsNull(p.Vencedor);
        }

        [Test]
        public void Repeticao_tripla_empata()
        {
            var p = Jogada("g1f3", "g8f6", "f3g1", "f6g8", "g1f3", "g8f6", "f3g1", "f6g8");
            Assert.AreEqual(FimDoXadrez.Repeticao, p.Fim);
        }

        [Test]
        public void Cinquenta_lances_sem_captura_empata()
        {
            var p = PartidaDeXadrez.DeFen("4k3/8/8/8/8/8/8/R3K3 w - - 99 80");
            Assert.IsTrue(p.Jogar("a1a2"));
            Assert.AreEqual(FimDoXadrez.Cinquenta, p.Fim);
        }

        [Test]
        public void Material_insuficiente_empata()
        {
            var p = PartidaDeXadrez.DeFen("4k3/8/8/8/8/8/3r4/4KB2 w - - 0 1");
            Assert.IsTrue(p.Jogar("e1d2"));
            Assert.AreEqual(FimDoXadrez.MaterialInsuficiente, p.Fim);
        }

        [Test]
        public void Desistir_e_tempo_esgotado()
        {
            var p = new PartidaDeXadrez();
            p.Desistir(CorNoXadrez.Brancas);
            Assert.AreEqual(CorNoXadrez.Pretas, p.Vencedor);
            Assert.IsFalse(p.Jogar("e2e4"));

            var t = PartidaDeXadrez.DeFen("4k3/8/8/8/8/8/8/4K2Q b - - 0 1");
            t.TempoEsgotado(CorNoXadrez.Pretas);
            Assert.AreEqual(FimDoXadrez.Tempo, t.Fim);

            var soRei = PartidaDeXadrez.DeFen("4k3/8/8/8/8/8/8/4K2q w - - 0 1");
            soRei.TempoEsgotado(CorNoXadrez.Pretas);
            Assert.AreEqual(FimDoXadrez.EmpateNoTempo, soRei.Fim);
        }

        [Test]
        public void Notacao_desambigua_cavalos()
        {
            var p = PartidaDeXadrez.DeFen("4k3/8/8/8/8/5N2/8/1N2K3 w - - 0 1");
            Assert.IsTrue(p.Jogar("b1d2"));
            Assert.AreEqual("Nbd2", p.Notacao[0]);
        }

        [Test]
        public void Relogio_desconta_so_de_quem_joga_e_esgota()
        {
            var r = new RelogioDeXadrez(60000, 2000);
            r.Iniciar(0);
            Assert.IsTrue(r.Jogou(10000));
            Assert.AreEqual(52000, r.Restante(CorNoXadrez.Brancas, 10000));
            Assert.AreEqual(55000, r.Restante(CorNoXadrez.Pretas, 15000));
            Assert.IsTrue(r.Esgotou(70001));
            Assert.IsFalse(r.Jogou(70001));
        }

        [Test]
        public void Aposta_vencedor_leva_tudo_e_empate_devolve()
        {
            Assert.IsTrue(RegrasDaApostaDoXadrez.Valida(50, 50, 80));
            Assert.IsFalse(RegrasDaApostaDoXadrez.Valida(50, 49, 80));
            Assert.IsFalse(RegrasDaApostaDoXadrez.Valida(-1, 10, 10));
            Assert.AreEqual((100L, 0L), RegrasDaApostaDoXadrez.Pagamento(CorNoXadrez.Brancas, 50));
            Assert.AreEqual((50L, 50L), RegrasDaApostaDoXadrez.Pagamento(null, 50));
        }
    }
}
