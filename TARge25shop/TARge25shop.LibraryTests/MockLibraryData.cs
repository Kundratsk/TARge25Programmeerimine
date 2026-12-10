using Microsoft.EntityFrameworkCore;
using TARge25shop.Core.Domain;
using TARge25shop.Data;

namespace TARge25shop.LibraryTests
{
    public class MockLibraryData : IDisposable
    {
        public TARge25ShopContext Context { get; }

        public Book BookA { get; }
        public Book BookB { get; }
        public Book BookC { get; }

        public Reader ReaderA { get; }
        public Loan LoanA { get; }

        public MockLibraryData()
        {
            // Each test uses a unique database.
            // Tests do not share data or depend on execution order.

            var options = new DbContextOptionsBuilder<TARge25ShopContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            Context = new TARge25ShopContext(options);

            BookA = new Book
            {
                Id = Guid.NewGuid(),
                Title = "Tarkvara testimine",
                Author = "Mari Tamm",
                PublishedYear = 2020,
                IsAvailable = true
            };

            BookB = new Book
            {
                Id = Guid.NewGuid(),
                Title = "Andmebaaside alused",
                Author = "Jaan Kask",
                PublishedYear = 2010,
                IsAvailable = false
            };

            BookC = new Book
            {
                Id = Guid.NewGuid(),
                Title = "Veebirakendused",
                Author = "Liis Saar",
                PublishedYear = 2020,
                IsAvailable = true
            };

            ReaderA = new Reader
            {
                Id = Guid.NewGuid(),
                FullName = "Kati Kask",
                Email = "kati.kask@example.test"
            };

            LoanA = new Loan
            {
                Id = Guid.NewGuid(),
                BookId = BookB.Id,
                ReaderId = ReaderA.Id,
                LoanDate = DateTime.Now.AddDays(-5),
                ReturnDate = null
            };

            Context.Books.AddRange(BookA, BookB, BookC);
            Context.Readers.Add(ReaderA);
            Context.Loans.Add(LoanA);

            Context.SaveChanges();
            Context.ChangeTracker.Clear();
        }

        public void Dispose()
        {
            Context.Dispose();
        }
    }
}