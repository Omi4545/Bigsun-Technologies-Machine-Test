using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;
using BookMVC.Models;

namespace BookMVC.Controllers
{
    public class MembersController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public MembersController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        // GET: /Members
        public async Task<IActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient("MembersApi");
            var members = await client.GetFromJsonAsync<List<Member>>("api/members");
            return View(members ?? new List<Member>());
        }

        // GET: /Members/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var client = _httpClientFactory.CreateClient("MembersApi");
            var member = await client.GetFromJsonAsync<Member>($"api/members/{id}");
            if (member == null) return NotFound();
            return View(member);
        }

        // GET: /Members/Create
        public IActionResult Create() => View();

        // POST: /Members/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Member model)
        {
            if (!ModelState.IsValid) return View(model);

            var client = _httpClientFactory.CreateClient("MembersApi");
            var response = await client.PostAsJsonAsync("api/members", new
            {
                Name = model.Name,
                Email = model.Email,
                Phone = model.Phone
            });

            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(Index));

            // show API error in view
            var text = await response.Content.ReadAsStringAsync();
            ModelState.AddModelError(string.Empty, string.IsNullOrWhiteSpace(text) ? "API error" : text);
            return View(model);
        }

        // GET: /Members/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var client = _httpClientFactory.CreateClient("MembersApi");
            var member = await client.GetFromJsonAsync<Member>($"api/members/{id}");
            if (member == null) return NotFound();
            return View(member);
        }

        // POST: /Members/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Member model)
        {
            if (id != model.MemberId) return BadRequest();

            if (!ModelState.IsValid) return View(model);

            var client = _httpClientFactory.CreateClient("MembersApi");
            var response = await client.PutAsJsonAsync($"api/members/{id}", model);

            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(Index));

            var text = await response.Content.ReadAsStringAsync();
            ModelState.AddModelError(string.Empty, string.IsNullOrWhiteSpace(text) ? "API error" : text);
            return View(model);
        }

        // GET: /Members/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var client = _httpClientFactory.CreateClient("MembersApi");
            var member = await client.GetFromJsonAsync<Member>($"api/members/{id}");
            if (member == null) return NotFound();
            return View(member);
        }

        // POST: /Members/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var client = _httpClientFactory.CreateClient("MembersApi");
            var response = await client.DeleteAsync($"api/members/{id}");
            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(Index));

            var text = await response.Content.ReadAsStringAsync();
            TempData["Error"] = string.IsNullOrWhiteSpace(text) ? "API error during delete" : text;
            return RedirectToAction(nameof(Index));
        }
    }
}
