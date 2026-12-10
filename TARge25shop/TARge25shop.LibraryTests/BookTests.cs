using Microsoft.EntityFrameworkCore;
using TARge25shop.ApplicationServices.Services;
using TARge25shop.Core.Dto;
using Xunit;

namespace TARge25shop.LibraryTests
{
    public class BookTests
    {
        // X1 - Raamatu lisamine
        [Fact]
        public async Task Should_CreateBook_WithAvailabilityTrue()
        {
            // Arrange
            using var data = new MockLibraryData();
            var service = new BookServices(data.Context);

            var dto = new BookDto
            {
                Title = "New Book",
                Author = "Test Author",
                PublishedYear = 2025
            };

            // Act
            var result = await service.Create(dto);

            // Assert
            Assert.NotNull(result);

            data.Context.ChangeTracker.Clear();

            var savedBook = await service.DetailAsync(result.Id);

            Assert.NotNull(savedBook);
            Assert.Equal(dto.Title, savedBook.Title);
            Assert.True(savedBook.IsAvailable);
        }

        // X2 - Ilmumisaasta järgi otsimine
        [Fact]
        public async Task Should_ReturnBooks_ByPublishedYear()
        {
            // Arrange
            using var data = new MockLibraryData();
            var service = new BookServices(data.Context);

            // Act
            var result = await service.GetByYear(2020);

            // Assert
            Assert.Equal(2, result.Count);
            Assert.Contains(result, x => x.Id == data.BookA.Id);
            Assert.Contains(result, x => x.Id == data.BookC.Id);
            Assert.DoesNotContain(result, x => x.Id == data.BookB.Id);
        }

        // X3 - Pealkirja järgi otsimine
        [Fact]
        public async Task Should_ReturnCorrectBook_ByTitle()
        {
            // Arrange
            using var data = new MockLibraryData();
            var service = new BookServices(data.Context);

            // Act
            var result = await service.GetByTitle("Andmebaaside alused");

            // Assert
            var book = Assert.Single(result);

            Assert.Equal(data.BookB.Id, book.Id);
            Assert.Equal("Andmebaaside alused", book.Title);
        }

        // X3 - Puuduva pealkirja otsimine
        [Fact]
        public async Task Should_ReturnEmptyList_When_TitleDoesNotExist()
        {
            // Arrange
            using var data = new MockLibraryData();
            var service = new BookServices(data.Context);

            // Act
            var result = await service.GetByTitle("Nonexistent Book");

            // Assert
            Assert.Empty(result);
        }

        // X5 - Raamatu pealkirja muutmine
        [Fact]
        public async Task Should_UpdateBookTitle()
        {
            // Arrange
            using var data = new MockLibraryData();
            var service = new BookServices(data.Context);

            var dto = new BookDto
            {
                Id = data.BookA.Id,
                Title = "Updated Title",
                Author = data.BookA.Author,
                PublishedYear = data.BookA.PublishedYear
            };

            // Act
            var result = await service.Update(dto);

            // Assert
            Assert.NotNull(result);

            data.Context.ChangeTracker.Clear();

            var updatedBook = await service.DetailAsync(data.BookA.Id);

            Assert.NotNull(updatedBook);
            Assert.Equal("Updated Title", updatedBook.Title);
        }

        // X8 - Laenutatud raamatu kustutamise keeld
        [Fact]
        public async Task Should_NotDeleteBook_When_BookHasLoans()
        {
            // Arrange
            using var data = new MockLibraryData();
            var service = new BookServices(data.Context);

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(
                () => service.Delete(data.BookB.Id));

            data.Context.ChangeTracker.Clear();

            var book = await service.DetailAsync(data.BookB.Id);

            Assert.NotNull(book);

            Assert.True(await data.Context.Loans
                .AnyAsync(x => x.BookId == data.BookB.Id));
        }

        // X8 - Seoseta raamatu kustutamine
        [Fact]
        public async Task Should_DeleteBook_When_BookHasNoLoans()
        {
            // Arrange
            using var data = new MockLibraryData();
            var service = new BookServices(data.Context);

            // Act
            var result = await service.Delete(data.BookA.Id);

            // Assert
            Assert.NotNull(result);

            data.Context.ChangeTracker.Clear();

            var deletedBook = await service.DetailAsync(data.BookA.Id);

            Assert.Null(deletedBook);
        }

        // X10 - Autori järgi otsimine
        [Fact]
        public async Task Should_ReturnCorrectBook_ByAuthor()
        {
            // Arrange
            using var data = new MockLibraryData();
            var service = new BookServices(data.Context);

            // Act
            var result = await service.GetByAuthor("Mari Tamm");

            // Assert
            var book = Assert.Single(result);

            Assert.Equal(data.BookA.Id, book.Id);
            Assert.Equal("Mari Tamm", book.Author);
        }
    }
}