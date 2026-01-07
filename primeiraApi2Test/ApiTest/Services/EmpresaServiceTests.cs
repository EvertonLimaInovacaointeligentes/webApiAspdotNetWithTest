using primeiraAPI2.Container;
using primeiraAPI2.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApiTest.Services
{
    public class EmpresaServiceTests
    {
        [Fact]
      public async Task consultaEmpresa()
      {
            //Arrange
            long id = 1;
            Empresa emp = new Empresa();
            EmpresaService service = new EmpresaService();
            

            //Act

            emp = await service.empresa(1);

            //Assert
            Assert.Equal(emp.id,id);
        }
    }
}
