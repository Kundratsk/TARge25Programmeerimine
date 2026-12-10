using System;
using System.Collections.Generic;
using System.Text;
using TARge25shop.Core.Domain;
using TARge25shop.Core.Dto;

namespace TARge25shop.Core.ServiceInterface
{
    public interface IBookServices
    {
       Task<Book> Create(BookDto dto);
        Task<Book?> Update(BookDto dto);
        Task<Book?> DetailAsync(Guid id);
        Task<Book?> Delete(Guid id);
        Task<List<Book>> GetAllAsync();
        Task<List<Book>> GetByYear(int year);
        Task<List<Book>> GetByTitle(string title);
        Task<List<Book>> GetByAuthor(string author);
        Task<List<Book>> GetUnavailableBooks();
    }
}
