using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnitTestProject1
{
    public class CpfTests
    {
        [Fact]
        public void Deve_Criar_Cpf_Valido()
        {
            var cpf = Cpf.Create("39053344705");
            Assert.Equal("39053344705", cpf.Numero);
        }

        [Fact]
        public void Deve_Lancar_Excecao_Para_Cpf_Invalido()
        {
            Assert.Throws<DomainException>(() => Cpf.Create("11111111111"));
        }

        [Fact]
        public void Deve_Comparar_Dois_Cpfs_Iguais()
        {
            var cpf1 = Cpf.Create("39053344705");
            var cpf2 = Cpf.Create("39053344705");

            Assert.True(cpf1 == cpf2);
            Assert.Equal(cpf1, cpf2);
        }
    }
}