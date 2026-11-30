using System.Linq;
using ALotOfDamage.Core;
using NUnit.Framework;

namespace ALotOfDamage.Testes.EditMode
{
    public class DesenhosDeIconesTestes
    {
        static readonly string[] Menus = { "Inventario", "Upgrades", "Forja", "Followers", "Conquistas", "Bestiario", "Ascensao", "Reliquias", "Taverna",
            "Expedicoes", "Alquimia", "Ranking", "Conta", "Guilda", "Arena", "Cidade", "Conversa", "Menu", "Heroi", "Ouro", "Espada", "Ultimate", "Fugir", "Missoes" };

        [Test]
        public void Cada_icone_de_menu_tem_desenho_proprio_com_contorno()
        {
            var desenhos = Menus.Select(n => DesenhosDeIcones.Do(n).Pixels).ToList();
            for (int i = 0; i < desenhos.Count; i++)
            {
                Assert.Contains(Tons.Contorno, desenhos[i], Menus[i]);
                for (int j = i + 1; j < desenhos.Count; j++)
                    Assert.IsFalse(desenhos[i].SequenceEqual(desenhos[j]), Menus[i] + " = " + Menus[j]);
            }
        }

        [Test]
        public void Cada_tipo_de_habilidade_tem_icone_diferente_do_padrao()
        {
            var padrao = DesenhosDeIcones.Do("?").Pixels;
            foreach (TipoDeHabilidade t in System.Enum.GetValues(typeof(TipoDeHabilidade)))
                Assert.IsFalse(DesenhosDeIcones.Do(DesenhosDeIcones.DaHabilidade(t)).Pixels.SequenceEqual(padrao), t.ToString());
        }
    }
}
