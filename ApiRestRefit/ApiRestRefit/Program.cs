using Refit;
using System;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace ApiRestRefit
{
    class Program
    {
        static async Task Main(string[] args)
        {
            var cep = RestService.For<ICepService>("https://viacep.com.br/");
           
            string resposta = "s";

            do
            {
                Console.WriteLine("Informe seu Cep:");
                String cepInformado = Console.ReadLine().ToString();
                try
                {
                    Console.WriteLine("Consultando dados de Cep...");

                    //Chamada do refit
                    var retorno = await cep.GetAnddressAsync(cepInformado);
                    Console.WriteLine("\nEndereço encontrado:");


                    //Console.WriteLine($"\nLogradouro:{retorno.logradouro},\nBairro:{retorno.bairro},\nCidade:{retorno.localidade}");

                    Console.WriteLine(retorno.logradouro.ToString());
                    Console.WriteLine(retorno.bairro.ToString());
                    Console.WriteLine(retorno.localidade.ToString());

                    Console.WriteLine("\nConsultado");
                    //Console.ReadKey();
                }
                catch (Exception e)
                {
                    Console.WriteLine($"Erro na sessão: {e.Message}");
                }
                Console.Write("\nDeseja consultar outro Cep? (s/n): ");
                resposta = Console.ReadLine().ToLower();
            }
              while (resposta == "s");
            
            Console.WriteLine("\nPrograma finalizado.");
        }
    }
}
