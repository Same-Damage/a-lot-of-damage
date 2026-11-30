using System.Collections.Generic;
using System.Linq;
using ALotOfDamage.Core;
using NUnit.Framework;

namespace ALotOfDamage.Testes.EditMode
{
    public class CasosDeUsoDaContaTestes
    {
        class Armazem : IArmazemDaConta
        {
            DadosDaConta conta;
            public DadosDaConta Ler() => conta;
            public void Gravar(DadosDaConta c) => conta = c;
        }

        class Catalogo : CatalogoEmDados
        {
            public Catalogo()
            {
                classes = RegrasDaConta.ClassesJogaveis.Select(id => new DefinicaoDeClasse { Id = id, Nome = id.ToUpperInvariant() }).ToList();
            }
        }

        ContaEmUso conta;
        Catalogo catalogo;

        [SetUp]
        public void Criar()
        {
            conta = new ContaEmUso(new Armazem());
            catalogo = new Catalogo();
        }

        static AparenciaEscolhida Visual(Penteado p = Penteado.Curto) => new AparenciaEscolhida { Penteado = p };

        [Test]
        public void Lista_os_personagens_com_classe_e_estagio()
        {
            new CriarPersonagem(conta, catalogo).Executar("Ana", "mago", Visual());
            new CriarPersonagem(conta, catalogo).Executar("Bia", "ladino", Visual());
            var lista = new ListarPersonagens(conta, catalogo).Executar();
            Assert.AreEqual(2, lista.Count);
            Assert.AreEqual("Ana", lista[0].Nome);
            Assert.AreEqual("MAGO", lista[0].Classe);
            Assert.AreEqual(1, lista[0].Estagio);
            Assert.IsTrue(lista[0].Ativo);
            Assert.IsFalse(lista[1].Ativo);
        }

        [Test]
        public void Criar_devolve_o_motivo_da_recusa()
        {
            Assert.IsNull(new CriarPersonagem(conta, catalogo).Executar("Ana", "mago", Visual()));
            Assert.IsNotNull(new CriarPersonagem(conta, catalogo).Executar("Ana", "mago", Visual()));
        }

        [Test]
        public void Escolher_troca_o_progresso_que_o_jogo_ve()
        {
            new CriarPersonagem(conta, catalogo).Executar("Ana", "mago", Visual());
            new CriarPersonagem(conta, catalogo).Executar("Bia", "ladino", Visual());
            var lista = new ListarPersonagens(conta, catalogo).Executar();
            Assert.IsTrue(new EscolherPersonagem(conta, catalogo).Executar(lista[1].Id));
            Assert.AreEqual("ladino", conta.Carregar().ClasseId);
            var p = new ConsultarPersonagem(conta, catalogo).Executar();
            Assert.AreEqual("Bia", p.Nome);
            Assert.AreEqual(TipoDeArma.Adaga, p.Aparencia.Arma);
            Assert.AreEqual(RegrasDaConta.ParaTexto("ladino", Visual()), p.ParaRede);
        }

        [Test]
        public void Excluir_some_com_o_personagem()
        {
            new CriarPersonagem(conta, catalogo).Executar("Ana", "mago", Visual());
            var id = new ListarPersonagens(conta, catalogo).Executar()[0].Id;
            Assert.IsTrue(new ExcluirPersonagem(conta, catalogo).Executar(id));
            Assert.AreEqual(0, new ListarPersonagens(conta, catalogo).Executar().Count);
        }

        [Test]
        public void Camera_guarda_giro_e_zoom_do_personagem()
        {
            var camera = new CameraDoJogador(conta, catalogo);
            Assert.AreEqual(Progresso.GiroPadraoDaCamera, camera.Giro);
            Assert.AreEqual(RegrasDaCamera.DistanciaPadrao, camera.Distancia);
            camera.GuardarGiro(-45);
            camera.GuardarDistancia(20);
            Assert.AreEqual(315, camera.Giro);
            Assert.AreEqual(20, camera.Distancia);
            camera.GuardarDistancia(1);
            Assert.AreEqual(RegrasDaCamera.DistanciaMinima, camera.Distancia);
        }
    }
}
