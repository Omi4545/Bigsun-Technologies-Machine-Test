using Microsoft.AspNetCore.Mvc;
using BookMVC.Models;
using System.Net.Http.Json;

namespace BookMVC.Controllers;
public class ReportsController : Controller
{
    private readonly IHttpClientFactory _http;
    public ReportsController(IHttpClientFactory http) => _http = http;

    public async Task<IActionResult> TopBorrowed()
    {
        var client = _http.CreateClient("BooksApi");
        var data = await client.GetFromJsonAsync<List<TopBorrowedViewModel>>("/api/reports/top-borrowed");
        return View(data ?? new List<TopBorrowedViewModel>());
    }

    public async Task<IActionResult> Overdue()
    {
        var client = _http.CreateClient("BooksApi");
        var data = await client.GetFromJsonAsync<List<OverdueViewModel>>("/api/reports/overdue");
        return View(data ?? new List<OverdueViewModel>());
    }
}
