using ProvedorDomain;
using System.Diagnostics;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ProvedorTest
{
    [TestClass]
    public sealed class TestProvedorDomain
    {
        private JsonSerializerOptions OptionsJson()
        {
            return new JsonSerializerOptions { WriteIndented = true, ReferenceHandler = ReferenceHandler.IgnoreCycles };
        }

        private Cliente NovoCliente()
        {
            return new Cliente
            {
                Id = 1,
                Nome = "Sophia Souza",
                Documento = "123.456.789-09",
                Email = "sophia@email.com",
                Telefone = "(16) 99999-0000",
                DataCadastro = new DateTime(2026, 12, 1)
            };
        }

        private Plano NovoPlano()
        {
            return new Plano
            {
                Id = 1,
                Nome = "Fibra 500",
                VelocidadeDownload = 500,
                VelocidadeUpload = 250,
                Valor = 99.90m,
                Tecnologia = "Fibra",
                Ativo = true
            };
        }

        private Contrato NovoContrato()
        {
            return new Contrato
            {
                Id = 1,
                Cliente = NovoCliente(),
                Plano = NovoPlano(),
                DataInicio = new DateTime(2026, 12, 1),
                DiaVencimento = 10,
                ValorMensal = 89.90m,
                EnderecoInstalacao = "Rua das Flores, 100 - Centro",
                Status = "Ativo"
            };
        }

        [TestMethod]
        public void TestCliente()
        {
            var clienteJson = JsonSerializer.Serialize(NovoCliente(), OptionsJson());
            Debug.WriteLine(clienteJson);
            Assert.IsNotNull(clienteJson);
        }

        [TestMethod]
        public void TestPlano()
        {
            var planoJson = JsonSerializer.Serialize(NovoPlano(), OptionsJson());
            Debug.WriteLine(planoJson);
            Assert.IsNotNull(planoJson);
        }

        [TestMethod]
        public void TestContrato()
        {
            var contratoJson = JsonSerializer.Serialize(NovoContrato(), OptionsJson());
            Debug.WriteLine(contratoJson);
            Assert.IsNotNull(contratoJson);
        }

        [TestMethod]
        public void TestFatura()
        {
            var fatura = new Fatura
            {
                Id = 1,
                Contrato = NovoContrato(),
                Competencia = new DateTime(2026, 12, 1),
                DataVencimento = new DateTime(2026, 12, 10),
                FormaPagamento = "PIX",
                Status = "Aberta",
                Itens = new List<FaturaItem>
                {
                    new FaturaItem { Id = 1, Descricao = "Mensalidade", Valor = 89.90m },
                    new FaturaItem { Id = 2, Descricao = "Desconto", Valor = -10.00m }
                }
            };
            fatura.ValorTotal = fatura.Itens.Sum(i => i.Valor);

            var faturaJson = JsonSerializer.Serialize(fatura, OptionsJson());
            Debug.WriteLine(faturaJson);
            Assert.IsNotNull(faturaJson);
            Assert.AreEqual(79.90m, fatura.ValorTotal);
        }

        [TestMethod]
        public void TestEquipamento()
        {
            var equipamento = new Equipamento { Id = 1, Tipo = "ONU", Modelo = "Huawei HG8145", NumeroSerie = "SN123456", Mac = "AA:BB:CC:DD:EE:FF" };
            var equipamentoJson = JsonSerializer.Serialize(equipamento, OptionsJson());
            Debug.WriteLine(equipamentoJson);
            Assert.IsNull(equipamento.Contrato);
        }

        [TestMethod]
        public void TestChamado()
        {
            var chamado = new Chamado
            {
                Id = 1,
                Contrato = NovoContrato(),
                Tipo = "Suporte",
                Descricao = "Internet caindo à noite",
                DataAbertura = new DateTime(2026, 12, 2, 20, 0, 0),
                Status = "Aberto"
            };
            var chamadoJson = JsonSerializer.Serialize(chamado, OptionsJson());
            Debug.WriteLine(chamadoJson);
            Assert.IsNull(chamado.DataFechamento);
        }
    }
}
