using Microsoft.AspNetCore.Mvc;
using ClubesMVC.Models;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace ClubesMVC.Controllers
{
    public class ClubesController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        private const string ApiUrl = "https://localhost:7198/api/clubes";

        public ClubesController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> Index()
        {
            var httpClient = _httpClientFactory.CreateClient();
            var httpClientHandler = new HttpClientHandler();
            httpClientHandler.ServerCertificateCustomValidationCallback =
                (message, cert, chain, errors) => true;

            using (var clientWithHandler = new HttpClient(httpClientHandler))
            {
                var response = await clientWithHandler.GetAsync(ApiUrl);

                List<Club> listaDeClubes = new List<Club>();

                if (response.IsSuccessStatusCode)
                {
                    var jsonString = await response.Content.ReadAsStringAsync();

                    var options = new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    };

                    listaDeClubes = JsonSerializer.Deserialize<List<Club>>(jsonString, options) ?? listaDeClubes;
                }

                return View(listaDeClubes);
            }
        }
    }
}
