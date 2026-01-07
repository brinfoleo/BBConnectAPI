using BBConnectAPI.Model;
using BBConnectAPI.Model.Retorno;
using BBConnectAPI.Model.Retorno.ListaDeBoletos;
//using Newtonsoft.Json;
using System;
using System.IO;
using System.Text.Json;
public class Program
{
    private string AGENCIA_ID = ConfigurationReader.AGENCIA_ID;
    private string CONTA_ID = ConfigurationReader.CONTA_ID;
    private string CLIENT_ID = ConfigurationReader.CLIENT_ID;
    private string CLIENT_SECRET = ConfigurationReader.CLIENT_SECRET;
    private string DEVELOPER_APPLICATION_KEY = ConfigurationReader.DEVELOPER_APPLICATION_KEY;
    private string ENDPOINT = ConfigurationReader.ENDPOINT;
    private string ENDPOINTTOKEN = ConfigurationReader.ENDPOINTTOKEN;

    private static async Task ListarBoleto()
    {

        var bbApi = new BBCobrancaAPI();

        try
        {
            
            string resultadoConsulta = await bbApi.ListarBoletos(
                        $"boletos?gw-dev-app-key={ConfigurationReader.DEVELOPER_APPLICATION_KEY}" +
                        $"&indicadorSituacao=B&agenciaBeneficiario={ConfigurationReader.AGENCIA_ID}" +
                        $"&contaBeneficiario={ConfigurationReader.CONTA_ID}");
           
            Console.WriteLine(resultadoConsulta);
        }
        catch (Exception ex)
        {
            Console.WriteLine("");
            Console.WriteLine($"(ListarBoletos) Erro: {ex.Message}");
            Console.WriteLine("");
        }

    }
    private static async Task IncluirBoleto(string filePath)
    {


        var bbApi = new BBCobrancaAPI();

        try
        {
            Console.WriteLine("Carregando o arquivo: " + filePath);

            string resultadoConsulta = await bbApi.AdicionarBoleto($"boletos?gw-dev-app-key={ConfigurationReader.DEVELOPER_APPLICATION_KEY}", LerConteudoArquivo(filePath));
            Console.WriteLine(resultadoConsulta);
            GerarArquivo(AppDomain.CurrentDomain.BaseDirectory + "/retorno.txt", resultadoConsulta);

        }
        catch (Exception ex)
        {
            Console.WriteLine("");
            Console.WriteLine($"Erro: {ex.Message}");
            Console.WriteLine("");


        }
    }
    public static void GerarArquivo(string caminhoDoArquivo, string conteudo)
    {
        try
        {
            // Cria um novo arquivo de texto ou sobrescreve um existente
            File.WriteAllText(caminhoDoArquivo, conteudo);

            //Console.WriteLine($"Arquivo '{caminhoDoArquivo}' gerado com sucesso!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro ao gerar o arquivo: {ex.Message}");

        }
    }
    private static string LerConteudoArquivo(string caminhoArquivo)
    {
        try
        {
            // Verifica se o arquivo existe
            if (!File.Exists(caminhoArquivo))
            {
                return null;
            }

            // Lê todo o conteúdo do arquivo e retorna como string
            string conteudo = File.ReadAllText(caminhoArquivo);
            return conteudo;
        }
        catch (Exception ex)
        {
            // Trata erros de leitura de arquivo
            Console.WriteLine($"Erro ao ler o arquivo: {ex.Message}");
            return null;
        }
    }
    static async Task Main(string[] args)
    {
        if (args.Length == 0)
        {
            Console.WriteLine("-l : Lista todos os boletos");
            Console.WriteLine("-i : Registrar boleto.");
        }
        else if (args[0] == "-l")
        {
            Console.WriteLine("### Listando boletos ###");
            Console.WriteLine("");

            await ListarBoleto();
        }
        else if (args[0] == "-i")
        {
            Console.WriteLine("### Registrando boleto ###");
            Console.WriteLine("");
            Console.WriteLine(" Arquivo contendo o boleto (formato: JSON): " + args[1]);
            Console.WriteLine("");
            await IncluirBoleto(args[1]);
        }
        else if (args[0] == "-t")
        {
            //################################################################################
            Console.WriteLine("### EXECUTANDO TESTES ###");
            Console.WriteLine("");
            var tokenBB = new TokenBB();
            

            string token = await tokenBB.ObterToken();

            if (token != null)
            {
                Console.WriteLine($"Token obtido: {token}");
            }
            else
            {
                Console.WriteLine("Falha ao obter o token.");
            }
            //################################################################################
        }

        //FIM do MEtodo
        Console.WriteLine(" - - FIM - - ");
        Console.WriteLine("*** Pressione qualquer tecla para finalizar! *** ");
        Console.ReadKey();
    }




}