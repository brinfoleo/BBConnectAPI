using System;
using System.IO;

public static class ConfigurationReader
{
    public static string AGENCIA_ID { get; private set; }
    public static string CONTA_ID { get; private set; }
    public static string CLIENT_ID { get; private set; }
    public static string CLIENT_SECRET { get; private set; }
    public static string DEVELOPER_APPLICATION_KEY { get; private set; }
    public static string ENDPOINT { get; private set; }
    public static string ENDPOINTTOKEN { get; private set; }

    static ConfigurationReader()
    {
        try
        {

            string environment = Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT") ?? "dev";


            string fileName = environment.ToLower() == "production" ? "prod.env" : "dev.env";

            string filePath = AppDomain.CurrentDomain.BaseDirectory + "\\config\\" + fileName;

            if (!File.Exists(filePath))
            {
                Console.WriteLine($"Aviso: Arquivo {fileName} não encontrado. Usando variáveis de sistema.");
                return;
            }
            Console.WriteLine($"Configurações carregadas do ambiente: {environment}");

            string[] lines = File.ReadAllLines(filePath);

            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line) || !line.Contains('=')) continue;
                
                string[] parts = line.Split(new[] { '=' }, 2);
                string key = parts[0].Trim().ToUpper();
                string value = parts[1].Trim();

                switch (key)
                {
                    case "CLIENT_ID": CLIENT_ID = value; break;
                    case "CLIENT_SECRET": CLIENT_SECRET = value; break;
                    case "DEVELOPER_APPLICATION_KEY": DEVELOPER_APPLICATION_KEY = value; break;
                    case "ENDPOINT": ENDPOINT = value; break;
                    case "ENDPOINTTOKEN": ENDPOINTTOKEN = value; break;
                    case "AGENCIA_ID": AGENCIA_ID = value; break;
                    case "CONTA_ID": CONTA_ID = value; break;
                }
            }
           
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ CRÍTICO: Erro ao carregar configurações: {ex.Message}");
           
        }
    }
}
