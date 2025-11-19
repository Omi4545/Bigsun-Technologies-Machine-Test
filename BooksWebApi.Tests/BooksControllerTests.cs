using BooksWebApi.Controllers;
using BooksWebApi.Data;
using BooksWebApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace BooksWebApi.Tests
{
    public class BooksControllerTests
    {
        private AppDbContext GetDbContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())   // Use in-memory DB
                .Options;

            return new AppDbContext(options);
        }

        [Fact]
        public async Task AddBook_ShouldReturnCreated_WhenBookIsValid()
        {
            // Arrange
            var context = GetDbContext();
            var controller = new BooksController(context);

            var newBook = new Book
            {
                Title = "Unit Testing Book",
                Author = "Test Author",
                ISBN = "1234567890",
                PublishedYear = 2024,
                AvailableCopies = 5
            };

            // Act
            var result = await controller.AddBook(newBook);

            // Assert
            var createdResult = Assert.IsType<CreatedAtActionResult>(result);
            var returnedBook = Assert.IsAssignableFrom<Book>(createdResult.Value);

            Assert.Equal("Unit Testing Book", returnedBook.Title);
        }
    }
}
