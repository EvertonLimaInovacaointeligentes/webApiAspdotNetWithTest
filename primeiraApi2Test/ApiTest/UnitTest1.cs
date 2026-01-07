using primeiraAPI2.Container;
using primeiraAPI2.Model;

namespace ApiTest
{
    public class UnitTest1
    {
        [Fact]
        public async void Test1()
        {
            //Arrange declarar variaveis
            var id = 0;
            var nome_fantasia = "descrição";
            var data_cadastro = "01/02/2024";
            

            //Act
            var empresa = new Empresa() { id = 0, nome_fantasia = "descrição",data_cadastro="01/02/2024" };

            //Assert
            Assert.Equal(empresa.id, id);
            Assert.Equal(empresa.nome_fantasia, nome_fantasia);
            Assert.Equal(empresa.data_cadastro, data_cadastro);

        }
    }
}