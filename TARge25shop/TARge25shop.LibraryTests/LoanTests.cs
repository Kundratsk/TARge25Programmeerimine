using TARge25shop.ApplicationServices.Services;
using TARge25shop.Core.Domain;
using Xunit;

namespace TARge25shop.LibraryTests
{
    public class LoanTests
    {
        // X4 - Aktiivsete laenutuste päring
        [Fact]
        public async Task Should_ReturnOnlyActiveLoans()
        {
            // Arrange
            using var data = new MockLibraryData();
            var service = new LoanServices(data.Context);

            var returnedLoan = new Loan
            {
                Id = Guid.NewGuid(),
                BookId = data.BookA.Id,
                ReaderId = data.ReaderA.Id,
                LoanDate = DateTime.Now.AddDays(-10),
                ReturnDate = DateTime.Now.AddDays(-2)
            };

            data.Context.Loans.Add(returnedLoan);
            await data.Context.SaveChangesAsync();

            // Act
            var result = await service.GetActiveLoans();

            // Assert
            var loan = Assert.Single(result);

            Assert.Equal(data.LoanA.Id, loan.Id);
            Assert.Null(loan.ReturnDate);
            Assert.DoesNotContain(result, x => x.Id == returnedLoan.Id);
        }

        // X6 - Raamatu tagastamine
        [Fact]
        public async Task Should_ReturnBook_AndSetAvailabilityTrue()
        {
            // Arrange
            using var data = new MockLibraryData();
            var service = new LoanServices(data.Context);
            var bookService = new BookServices(data.Context);

            // Act
            var result = await service.ReturnBook(data.LoanA.Id);

            // Assert
            Assert.NotNull(result);

            data.Context.ChangeTracker.Clear();

            var returnedLoan = await service.DetailAsync(data.LoanA.Id);
            var book = await bookService.DetailAsync(data.BookB.Id);

            Assert.NotNull(returnedLoan);
            Assert.NotNull(returnedLoan.ReturnDate);

            Assert.NotNull(book);
            Assert.True(book.IsAvailable);
        }

        // X9 - Konkreetse lugeja laenutused
        [Fact]
        public async Task Should_ReturnOnlySelectedReaderLoans()
        {
            // Arrange
            using var data = new MockLibraryData();
            var service = new LoanServices(data.Context);

            var readerB = new Reader
            {
                Id = Guid.NewGuid(),
                FullName = "Second Reader",
                Email = "second@example.test"
            };

            var returnedLoan = new Loan
            {
                Id = Guid.NewGuid(),
                BookId = data.BookA.Id,
                ReaderId = data.ReaderA.Id,
                LoanDate = DateTime.Now.AddDays(-10),
                ReturnDate = DateTime.Now.AddDays(-2)
            };

            var otherReaderLoan = new Loan
            {
                Id = Guid.NewGuid(),
                BookId = data.BookC.Id,
                ReaderId = readerB.Id,
                LoanDate = DateTime.Now,
                ReturnDate = null
            };

            data.Context.Readers.Add(readerB);
            data.Context.Loans.AddRange(returnedLoan, otherReaderLoan);

            var bookC = await data.Context.Books.FindAsync(data.BookC.Id);
            bookC!.IsAvailable = false;

            await data.Context.SaveChangesAsync();

            // Act
            var result = await service.GetLoansByReader(data.ReaderA.Id);

            // Assert
            Assert.Equal(2, result.Count);

            Assert.All(result,
                x => Assert.Equal(data.ReaderA.Id, x.ReaderId));

            Assert.Contains(result, x => x.ReturnDate == null);
            Assert.Contains(result, x => x.ReturnDate != null);

            Assert.DoesNotContain(result,
                x => x.ReaderId == readerB.Id);
        }

        // X12 - Laenutuse seosed
        [Fact]
        public async Task Should_ReturnLoan_WithCorrectBookAndReader()
        {
            // Arrange
            using var data = new MockLibraryData();
            var service = new LoanServices(data.Context);

            // Act
            var result = await service.GetLoansByReader(data.ReaderA.Id);

            // Assert
            var loan = Assert.Single(result);

            Assert.Equal(data.BookB.Id, loan.BookId);
            Assert.Equal(data.ReaderA.Id, loan.ReaderId);

            Assert.NotNull(loan.Book);
            Assert.NotNull(loan.Reader);

            Assert.Equal(loan.BookId, loan.Book.Id);
            Assert.Equal(loan.ReaderId, loan.Reader.Id);

            Assert.Equal(data.BookB.Title, loan.Book.Title);
            Assert.Equal(data.ReaderA.FullName, loan.Reader.FullName);
        }
    }
}