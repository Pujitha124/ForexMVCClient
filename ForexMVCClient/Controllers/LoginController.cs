using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;

public class LoginController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;

    public LoginController(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    [HttpGet]
    public IActionResult Index() => View();

    [HttpPost]
    public async Task<IActionResult> Index(string username, string password)
    {
        var client = _httpClientFactory.CreateClient();
        var content = new StringContent(JsonConvert.SerializeObject(new { username, password }), Encoding.UTF8, "application/json");

        var response = await client.PostAsync("https://localhost:44386/api/Auth/login", content);
        if (!response.IsSuccessStatusCode) { ViewBag.Error = "Invalid login"; return View(); }

        var token = JsonConvert.DeserializeObject<dynamic>(await response.Content.ReadAsStringAsync()).token;
        HttpContext.Session.SetString("JWT", (string)token);

        return RedirectToAction("Index", "Home");
    }
}
