using ALotOfDamage.Core;
using NUnit.Framework;

namespace ALotOfDamage.Testes.EditMode
{
    public class RegrasDosEfeitosTestes
    {
        [Test]
        public void Cada_habilidade_de_status_aplica_o_seu_efeito()
        {
            Assert.AreEqual(EfeitoDeStatus.Envenenado, RegrasDosEfeitos.DaHabilidade(TipoDeHabilidade.Veneno));
            Assert.AreEqual(EfeitoDeStatus.Sangrando, RegrasDosEfeitos.DaHabilidade(TipoDeHabilidade.GolpeDuplo));
            Assert.AreEqual(EfeitoDeStatus.Atordoado, RegrasDosEfeitos.DaHabilidade(TipoDeHabilidade.Critico));
            Assert.IsNull(RegrasDosEfeitos.DaHabilidade(TipoDeHabilidade.Golpe));
        }

        [Test]
        public void Dano_por_segundo_vence_a_cada_segundo_enquanto_dura()
        {
            var e = new EfeitosNoInimigo();
            e.Aplicar(EfeitoDeStatus.Queimando, 3, 10);
            Assert.AreEqual(0, e.Avancar(0.5f));
            Assert.AreEqual(10, e.Avancar(0.5f));
            Assert.AreEqual(20, e.Avancar(2f));
            Assert.AreEqual(0, e.Avancar(5f));
            Assert.IsFalse(e.Tem(EfeitoDeStatus.Queimando));
        }

        [Test]
        public void Aplicar_de_novo_renova_a_duracao_e_fica_com_o_maior_dano()
        {
            var e = new EfeitosNoInimigo();
            e.Aplicar(EfeitoDeStatus.Sangrando, 2, 5);
            e.Avancar(1.5f);
            e.Aplicar(EfeitoDeStatus.Sangrando, 2, 3);
            Assert.AreEqual(2, e.Restante(EfeitoDeStatus.Sangrando), 1e-4);
            Assert.AreEqual(5, e.DanoPorSegundo(EfeitoDeStatus.Sangrando));
        }

        [Test]
        public void Atordoado_e_congelado_param_o_inimigo()
        {
            var e = new EfeitosNoInimigo();
            Assert.IsFalse(e.Parado);
            e.Aplicar(EfeitoDeStatus.Atordoado, RegrasDosEfeitos.DuracaoDoAtordoamento, 0);
            Assert.IsTrue(e.Parado);
            e.Avancar(RegrasDosEfeitos.DuracaoDoAtordoamento);
            Assert.IsFalse(e.Parado);
            e.Aplicar(EfeitoDeStatus.Congelado, 1, 0);
            Assert.IsTrue(e.Parado);
        }

        [Test]
        public void Limpar_tira_todos_os_efeitos()
        {
            var e = new EfeitosNoInimigo();
            e.Aplicar(EfeitoDeStatus.Envenenado, 5, 1);
            e.Aplicar(EfeitoDeStatus.Congelado, 5, 0);
            e.Limpar();
            Assert.IsFalse(e.Parado);
            Assert.AreEqual(0, e.Avancar(5));
        }

        [Test]
        public void Follower_de_dragao_queima_e_de_espirito_congela()
        {
            Assert.AreEqual(EfeitoDeStatus.Queimando, RegrasDosEfeitos.DoFollower(FamiliaDoFollower.Dragao, TipoDeHabilidade.Veneno));
            Assert.AreEqual(EfeitoDeStatus.Congelado, RegrasDosEfeitos.DoFollower(FamiliaDoFollower.Espirito, TipoDeHabilidade.Golpe));
            Assert.IsNull(RegrasDosEfeitos.DoFollower(FamiliaDoFollower.Besta, TipoDeHabilidade.Golpe));
        }

        [Test]
        public void Ultimate_do_mago_deixa_queimando()
        {
            Assert.AreEqual(EfeitoDeStatus.Queimando, RegrasDosEfeitos.DaUltimate("mago"));
            Assert.IsNull(RegrasDosEfeitos.DaUltimate("guerreiro"));
        }

        [Test]
        public void Chefe_muda_de_fase_em_dois_tercos_e_um_terco_da_vida()
        {
            Assert.AreEqual(0, RegrasDasFasesDoChefe.Fase(1.0));
            Assert.AreEqual(0, RegrasDasFasesDoChefe.Fase(0.67));
            Assert.AreEqual(1, RegrasDasFasesDoChefe.Fase(0.66));
            Assert.AreEqual(1, RegrasDasFasesDoChefe.Fase(0.34));
            Assert.AreEqual(2, RegrasDasFasesDoChefe.Fase(0.33));
            Assert.AreEqual(2, RegrasDasFasesDoChefe.Fase(0));
        }

        [Test]
        public void Cada_fase_ataca_mais_rapido_e_mais_forte()
        {
            for (int f = 1; f < RegrasDasFasesDoChefe.Fases; f++)
            {
                Assert.Less(RegrasDasFasesDoChefe.IntervaloDeAtaque(f), RegrasDasFasesDoChefe.IntervaloDeAtaque(f - 1));
                Assert.Greater(RegrasDasFasesDoChefe.Forca(f), RegrasDasFasesDoChefe.Forca(f - 1));
            }
            Assert.AreEqual(1, RegrasDasFasesDoChefe.IntervaloDeAtaque(0));
            Assert.AreEqual(1, RegrasDasFasesDoChefe.Forca(0));
        }

        [Test]
        public void Golpe_mais_forte_tira_mais_vida_do_heroi()
        {
            var normal = new VidaDoHeroi(100);
            var bravo = new VidaDoHeroi(100);
            normal.LevarGolpe(true);
            bravo.LevarGolpe(true, RegrasDasFasesDoChefe.Forca(2));
            Assert.Less(bravo.Atual, normal.Atual);
        }
    }
}
