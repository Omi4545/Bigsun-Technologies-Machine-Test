using BookMVC.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;

namespace BookMVC.Controllers;

public class BooksController : Controller
{
    private readonly IHttpClientFactory _clientFactory;

    public BooksController(IHttpClientFactory clientFactory)
    {
        _clientFactory = clientFactory;
    }

    public async Task<IActionResult> Index()
    {
        var client = _clientFactory.CreateClient("BooksApi");
        var books = await client.GetFromJsonAsync<List<Book>>("/api/books");
        return View(books);
    }

    public async Task<IActionResult> Details(int id)
    {
        var client = _clientFactory.CreateClient("BooksApi");
        var book = await client.GetFromJsonAsync<Book>($"/api/books/{id}");
        return View(book);
    }

    public IActionResult Create() => View();

    [HttpPost]
    public async Task<IActionResult> Create(Book model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var client = _clientFactory.CreateClient("BooksApi");
        var response = await client.PostAsJsonAsync("/api/books", model);

        if (response.StatusCode == System.Net.HttpStatusCode.Conflict)
        {
            ModelState.AddModelError("", "ISBN already exists.");
            return View(model);
        }

        if (!response.IsSuccessStatusCode)
        {
            ModelState.AddModelError("", "Error saving book.");
            return View(model);
        }

        return RedirectToAction("Index");
    }

    public async Task<IActionResult> Edit(int id)
    {
        var client = _clientFactory.CreateClient("BooksApi");

        var book = await client.GetFromJsonAsync<Book>($"/api/books/{id}");

        if (book == null)
            return NotFound();

        return View(book);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(Book model)
    {
        var client = _clientFactory.CreateClient("BooksApi");

        var response = await client.PutAsJsonAsync($"/api/books/{model.BookId}", model);

        if (response.IsSuccessStatusCode)
            return RedirectToAction("Index");

        // Read API validation message
        var errorMessage = await response.Content.ReadAsStringAsync();

        ModelState.AddModelError(string.Empty, errorMessage);

        return View(model);
    }

    [HttpPost]
    

    public async Task<IActionResult> Delete(int id)
    {
        var client = _clientFactory.CreateClient("BooksApi");
        await client.DeleteAsync($"/api/books/{id}");

        return RedirectToAction("Index");
    }
}
