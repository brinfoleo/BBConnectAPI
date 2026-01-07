using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.Collections.Generic;
using BBConnectAPI;


public class BBCobrancaAPI
{
    private readonly HttpClient _httpClient = new HttpClient();


    private async Task<string> GetAccessToken()
    {
        var tokenBB = new TokenBB();
        string token = await tokenBB.ObterToken();
        return token;
    }
    /// <summary>
    /// Lista todos os boletos
    /// </summary>
    /// <param name="recurso"></param>
    /// <param name="queryParams"></param>
    /// <returns></returns>
    public async Task<string> ListarBoletos(string recurso, string queryParams = null)
    {
        var accessToken = await GetAccessToken();
        var request = new HttpRequestMessage(HttpMethod.Get, $"{ConfigurationReader.ENDPOINT}/{recurso}{queryParams}");
        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        _httpClient.DefaultRequestHeaders.Add("x-developer-application-key", ConfigurationReader.DEVELOPER_APPLICATION_KEY);

        var response = await _httpClient.SendAsync(request);
        Console.WriteLine($"StatusCode: {response.StatusCode}");
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadAsStringAsync();
    }
    /// <summary>
    /// Registra um boleto no BB
    /// </summary>
    /// <param name="recurso"></param>
    /// <param name="strJSON">JSON contendo os dados do boleto</param>
    /// <param name="queryParams"></param>
    /// <returns></returns>
    public async Task<string> AdicionarBoleto(string recurso, string strJSON, string queryParams = null)
    {
        Console.WriteLine("   > Obtendo token...");
        var accessToken = await GetAccessToken();

        Console.WriteLine("   > Enviando requisicao ao BB...");

        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

        var content = new StringContent(strJSON, Encoding.UTF8, "application/json");
        var response = await _httpClient.PostAsync($"{ConfigurationReader.ENDPOINT}/{recurso}", content);
        return await response.Content.ReadAsStringAsync();
    }

}
