using Microsoft.AspNetCore.Mvc;
using WebApiFrontend.Models;
using System.Text.Json;
using System.Globalization;

namespace WebApiFrontend.Controllers
{
    public class UserController : Controller
    {

        private readonly HttpClient httpClient;

        public UserController(IHttpClientFactory factory)
        {

            httpClient = factory.CreateClient();
        }

   
        public async Task<IActionResult> Index()
        {
            string url = "http://localhost:5257/api/user/";

            var response = await httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                return View(new List<User>());
            }

            var json = await response.Content.ReadAsStringAsync();

            var users = JsonSerializer.Deserialize<List<User>>(
                json,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                }
            );

            //return Json(users);
            return View(users);
        }
    }
}

