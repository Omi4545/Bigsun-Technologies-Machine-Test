using Microsoft.AspNetCore.Mvc;
using BookMVC.Models;
using System.Net.Http.Json;

namespace BookMVC.Controllers
{
    public class BorrowController : Controller
    {
        private readonly IHttpClientFactory _http;

        public BorrowController(IHttpClientFactory http) => _http = http;

        // -------------------------------------------------------
        // SHOW BORROW FORM
        // -------------------------------------------------------
        public IActionResult Create() => View();


        // -------------------------------------------------------
        // BORROW BOOK (POST)
        // -------------------------------------------------------
        [HttpPost]
        public async Task<IActionResult> Create(int memberId, int bookId)
        {
            var client = _http.CreateClient("BooksApi");

            var dto = new { MemberId = memberId, BookId = bookId };
            var response = await client.PostAsJsonAsync("/api/borrow", dto);

            if (response.IsSuccessStatusCode)
            {
                TempData["Message"] = "Book borrowed successfully.";
                return RedirectToAction("Index", "Books");
            }

            var err = await response.Content.ReadAsStringAsync();
            ModelState.AddModelError("", err);
            return View();
        }


        // -------------------------------------------------------
        // SHOW RETURN FORM
        // -------------------------------------------------------
        public IActionResult Return() => View();


        // -------------------------------------------------------
        // RETURN BOOK (POST)
        // -------------------------------------------------------
        [HttpPost]
        public async Task<IActionResult> Return(int borrowId)
        {
            var client = _http.CreateClient("BooksApi");

            var dto = new { BorrowId = borrowId };
            var response = await client.PostAsJsonAsync("/api/borrow/return", dto);

            if (response.IsSuccessStatusCode)
            {
                TempData["Message"] = "Book returned successfully.";
                return RedirectToAction("Index", "Books");
            }

            var err = await response.Content.ReadAsStringAsync();
            ModelState.AddModelError("", err);
            return View();
        }


        // -------------------------------------------------------
        // GET ALL BORROWED BOOKS FOR A MEMBER
        // -------------------------------------------------------
        // GET /Borrow/Member -> Show all unreturned borrowed books
        public async Task<IActionResult> Member()
        {
            var client = _http.CreateClient("BooksApi");
            var list = await client.GetFromJsonAsync<List<MemberBorrowedViewModel>>("/api/borrow/unreturned");

            return View(list ?? new List<MemberBorrowedViewModel>());
        }


    }
}
