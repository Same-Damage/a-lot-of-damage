using System.Linq;
using ALotOfDamage.Core;
using NUnit.Framework;

namespace ALotOfDamage.Testes
{
    public class MesaDeXadrezTestes
    {
        static ResultadoNaMesa Fazer(MesaDeXadrez m, AcaoDoXadrez a, string quem, long agora, string texto = "", long aposta = 0, long essencia = 100) =>
            RegrasDaMesaDeXadrez.Executar(m, a, quem, quem, texto, aposta, essencia, agora);

        static MesaDeXadrez Comecada(long aposta = 20)
        {
            var m = new MesaDeXadrez();
            Fazer(m, AcaoDoXadrez.Sentar, "ana", 0, aposta: aposta);
            Fazer(m, AcaoDoXadrez.Sentar, "bia", 1000);
            return m;
        }

        [Test]
        public void Partida_comeca_quando_o_segundo_senta_e_tira_a_aposta_dos_dois()
        {
            var m = new MesaDeXadrez();
            Assert.IsFalse(Fazer(m, AcaoDoXadrez.Sentar, "ana", 0, aposta: 20).Acertos.Any());
            Assert.IsFalse(m.Comecou);
            var r = Fazer(m, AcaoDoXadrez.Sentar, "bia", 1000);
            Assert.IsTrue(m.Comecou);
            Assert.AreEqual("ana", m.Brancas);
            Assert.AreEqual(2, r.Acertos.Count);
            Assert.IsTrue(r.Acertos.All(a => a.Valor == -20));
        }

        [Test]
        public void Sem_essencia_para_a_aposta_nao_senta()
        {
            var m = new MesaDeXadrez();
            Assert.IsNotNull(Fazer(m, AcaoDoXadrez.Sentar, "ana", 0, aposta: 50, essencia: 10).Erro);
            Fazer(m, AcaoDoXadrez.Sentar, "ana", 0, aposta: 50);
            Assert.IsNotNull(Fazer(m, AcaoDoXadrez.Sentar, "bia", 0, essencia: 49).Erro);
            Assert.IsFalse(m.Comecou);
        }

        [Test]
        public void So_quem_esta_na_vez_joga_e_lance_invalido_e_recusado()
        {
            var m = Comecada();
            Assert.IsNotNull(Fazer(m, AcaoDoXadrez.Jogar, "bia", 2000, "e7e5").Erro);
            Assert.IsNotNull(Fazer(m, AcaoDoXadrez.Jogar, "ana", 2000, "e2e5").Erro);
            Assert.IsNotNull(Fazer(m, AcaoDoXadrez.Jogar, "zé", 2000, "e2e4").Erro);
            Assert.IsNull(Fazer(m, AcaoDoXadrez.Jogar, "ana", 2000, "e2e4").Erro);
            Assert.AreEqual(1, m.Lances.Count);
        }

        [Test]
        public void Mate_paga_o_dobro_ao_vencedor()
        {
            var m = Comecada();
            string[] l = { "e2e4", "e7e5", "f1c4", "b8c6", "d1h5", "g8f6", "h5f7" };
            ResultadoNaMesa r = null;
            for (int i = 0; i < l.Length; i++) r = Fazer(m, AcaoDoXadrez.Jogar, i % 2 == 0 ? "ana" : "bia", 2000 + i * 1000, l[i]);
            Assert.AreEqual(FimDoXadrez.XequeMate, m.Fim);
            Assert.AreEqual("ana", m.Vencedor);
            Assert.AreEqual(1, r.Acertos.Count);
            Assert.AreEqual(40, r.Acertos[0].Valor);
        }

        [Test]
        public void Tempo_esgotado_perde_mesmo_sem_lance()
        {
            var m = Comecada();
            var r = Fazer(m, AcaoDoXadrez.Ver, "bia", 1000 + RegrasDaApostaDoXadrez.TempoInicialMs + 1);
            Assert.AreEqual(FimDoXadrez.Tempo, m.Fim);
            Assert.AreEqual("bia", m.Vencedor);
            Assert.AreEqual(40, r.Acertos.Single().Valor);
        }

        [Test]
        public void Empate_combinado_devolve_a_aposta()
        {
            var m = Comecada();
            Fazer(m, AcaoDoXadrez.OferecerEmpate, "ana", 2000);
            Assert.IsFalse(Fazer(m, AcaoDoXadrez.AceitarEmpate, "ana", 2000).Mudou, "não aceita a própria oferta");
            var r = Fazer(m, AcaoDoXadrez.AceitarEmpate, "bia", 3000);
            Assert.AreEqual(FimDoXadrez.Acordo, m.Fim);
            Assert.AreEqual(2, r.Acertos.Count);
            Assert.IsTrue(r.Acertos.All(a => a.Valor == 20));
        }

        [Test]
        public void Desistir_da_a_vitoria_ao_outro_e_mesa_libera_depois()
        {
            var m = Comecada();
            Assert.IsNotNull(Fazer(m, AcaoDoXadrez.Levantar, "ana", 2000).Erro);
            Fazer(m, AcaoDoXadrez.Desistir, "ana", 2000);
            Assert.AreEqual("bia", m.Vencedor);
            Fazer(m, AcaoDoXadrez.Ver, "zé", 2000 + RegrasDaMesaDeXadrez.MostrarFimMs);
            Assert.IsTrue(m.Livre);
        }

        [Test]
        public void Levantar_antes_de_comecar_libera_o_lugar()
        {
            var m = new MesaDeXadrez();
            Fazer(m, AcaoDoXadrez.Sentar, "ana", 0, aposta: 10);
            Fazer(m, AcaoDoXadrez.Levantar, "ana", 10);
            Assert.IsTrue(m.Livre);
        }
    }
}
