using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using TARge25shop.Core.Domain;
using TARge25shop.Core.Dto;
using TARge25shop.Core.ServiceInterface;
using TARge25shop.Data;

namespace TARge25shop.ApplicationServices.Services
{
    public class BookServices : IBookServices 
    {

        private readonly TARge25ShopContext _context;
  
    public BookServices(TARge25ShopContext context)
        {
            _context = context;
        }



    public async Task<Book> Create(BookDto dto)
        {
            Book book = new();

            book.Id = Guid.NewGuid();
            book.Author = dto.Author;
            book.Title = dto.Title;
            book.PublishedYear = dto.PublishedYear;

            _context.Books.Add(book);
            await _context.SaveChangesAsync();

            return book;
        }

        public async Task<Book?> Delete(Guid id)
        {
            var result = await _context.Books
                .FirstOrDefaultAsync(x => x.Id == id);

            if (result == null)
            {
                return null;
            }
            var hasLoans = await _context.Loans
                .AnyAsync(x => x.BookId == id);

            if (hasLoans)
            {
                throw new InvalidOperationException(
                    "Cannot delete a book with loan history.");
            }

            _context.Books.Remove(result);
            await _context.SaveChangesAsync();

            return result;
        }

        public async Task<Book?> DetailAsync(Guid id)
        {
            var book = await _context.Books
                .Include(x => x.Loans)
                .ThenInclude(x => x.Reader)
                .FirstOrDefaultAsync(x => x.Id == id);

            return book;
        }

        public async Task<List<Book>> GetAllAsync()
        {
            var books = await _context.Books
                .ToListAsync();

            return books;
        }

        public async Task<Book?> Update(BookDto dto)
        {
            var book = await _context.Books
                .SingleOrDefaultAsync(x => x.Id == dto.Id);

            if (book == null)
            {
                return null;
            }


            book.Author = dto.Author;
            book.Title = dto.Title;
            book.PublishedYear = dto.PublishedYear;

            await _context.SaveChangesAsync();

            return book;
        }
        public async Task<List<Book>> GetByYear(int year)
        {
            var books = await _context.Books
                .Where(x => x.PublishedYear == year)
                .ToListAsync();

            return books;
        }
        public async Task<List<Book>> GetByTitle(string title)
        {
            var books = await _context.Books
                .Where(x => x.Title.Contains(title))
                .ToListAsync();

            return books;
        }

        public async Task<List<Book>> GetByAuthor(string author)
        {
            var books = await _context.Books
                .Where(x => x.Author.Contains(author))
                .ToListAsync();
            return books;
        }

        public async Task<List<Book>> GetUnavailableBooks()
        {
            var books = await _context.Books
                .Where(x => !x.IsAvailable)
                .ToListAsync();
            return books;
        }

    }
}