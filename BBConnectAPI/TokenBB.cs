using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;

public class TokenBB
{
    public async Task<string> ObterToken()
    {
        string clientId = ConfigurationReader.CLIENT_ID;
        string clientSecret = ConfigurationReader.CLIENT_SECRET;
        string escopos = "cobrancas.boletos-info cobrancas.boletos-requisicao";
        try
        {
            // 1. Codifica as credenciais em Base64
            string credenciais = $"{clientId}:{clientSecret}";
            string credenciaisBase64 = Convert.ToBase64String(Encoding.UTF8.GetBytes(credenciais));

            // 2. Cria o HttpClient para fazer a requisição
            using (HttpClient client = new HttpClient())
            {
                // 3. Define os headers da requisição
                client.DefaultRequestHeaders.Add("Authorization", $"Basic {credenciaisBase64}");

                // 4. Prepara o conteúdo do body da requisição
                var conteudo = new FormUrlEncodedContent(new[]
                {
                    new KeyValuePair<string, string>("grant_type", "client_credentials"),
                    new KeyValuePair<string, string>("scope", escopos)
                });

                // 5. Faz a requisição POST para o endpoint do token
                HttpResponseMessage resposta = await client.PostAsync(ConfigurationReader.ENDPOINTTOKEN , conteudo);
                
                //5.1 Adicionando Log para o content Type.
                //Console.WriteLine($"content Type: {conteudo.Headers.ContentType}");


                // 6. Verifica se a requisição foi bem-sucedida
                resposta.EnsureSuccessStatusCode();

                // 7. Lê o conteúdo da resposta como string
                string respostaString = await resposta.Content.ReadAsStringAsync();

                // 8. Faz o parse do JSON para obter o token
                JObject respostaJson = JObject.Parse(respostaString);
                string token = respostaJson["access_token"].ToString();

                // 9. Retorna o token
                return token;
            }
        }
        catch (HttpRequestException ex)
        {
            // Trata erros de requisição HTTP
            Console.WriteLine($"Erro na requisição: {ex.Message}");
            return null;
        }
        catch (Exception ex)
        {
            // Trata outros erros
            Console.WriteLine($"Erro inesperado: {ex.Message}");
            return null;
        }
    }


}