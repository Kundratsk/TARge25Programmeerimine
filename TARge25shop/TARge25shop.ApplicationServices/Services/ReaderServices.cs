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
    public class ReaderServices : IReaderServices
    {
        private readonly TARge25ShopContext _context;

        public ReaderServices(TARge25ShopContext context)
        {
            _context = context;
        }

        public async Task<Reader> Create(ReaderDto dto)
        {
            Reader reader = new();

            reader.Id = Guid.NewGuid();
            reader.FullName = dto.FullName;
            reader.Email = dto.Email;

            _context.Readers.Add(reader);
            await _context.SaveChangesAsync();

            return reader;
        }

        public async Task<Reader?> Delete(Guid id)
        {
            var result = await _context.Readers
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

            _context.Readers.Remove(result);
            await _context.SaveChangesAsync();

            return result;
        }

        public async Task<Reader?> DetailAsync(Guid id)
        {
            var result = await _context.Readers
                .FirstOrDefaultAsync(x => x.Id == id);

            return result;
        }

        public async Task<List<Reader>> GetAllAsync()
        {
            var result = await _context.Readers
                .ToListAsync();

            return result;
        }

        public async Task<Reader?> Update(ReaderDto dto)
        {
            var reader = await _context.Readers
                .SingleOrDefaultAsync(x => x.Id == dto.Id);

            if (reader == null)
            {
                return null;
            }

            reader.FullName = dto.FullName;
            reader.Email = dto.Email;

            await _context.SaveChangesAsync();

            return reader;


        }


    }
}
