using Microsoft.EntityFrameworkCore;
using TARge25shop.Core.Domain;
using TARge25shop.Core.ServiceInterface;
using TARge25shop.Data;

namespace TARge25shop.ApplicationServices.Services
{
    public class LoanServices : ILoanServices
    {

        private readonly TARge25ShopContext _context;

        public LoanServices(TARge25ShopContext context)
        {
            _context = context;
        }

        public async Task<Loan> BorrowBook(Guid bookId, Guid readerId)
        {
            // Leia raamat bookId järgi.
            var book = await _context.Books
                    .FirstOrDefaultAsync(x => x.Id == bookId);


            //Kontrolli, kas raamat eksisteerib.

            if (book == null)
            {
                throw new InvalidOperationException("Book not found.");
            }


            //Kontrolli, kas lugeja eksisteerib.
            var reader = await _context.Readers
                    .FirstOrDefaultAsync(x => x.Id == readerId);

            if (reader == null)
            {
                throw new InvalidOperationException("Reader not found.");
            }


            //Kontrolli, kas raamat on laenutamiseks saadaval.


            if (book.IsAvailable == false)
            {
                throw new InvalidOperationException("Book is not available.");
            }

            //Loo uus Loan objekt.

            Loan loan = new();
            //Määra raamatu IsAvailable = false.
            loan.Id = Guid.NewGuid();
            loan.BookId = bookId;
            loan.ReaderId = readerId;
            loan.LoanDate = DateTime.Now;
            book.IsAvailable = false;

            //Lisa laenutus andmebaasi.
            _context.Loans.Add(loan);

            //Salvesta muudatused ja tagasta laenutus.
            await _context.SaveChangesAsync();

            return loan;
        }

        public async Task<Loan?> DetailAsync(Guid Id)
        {
            var loan = await _context.Loans
                .FirstOrDefaultAsync(x => x.Id == Id);

            return loan;
        }

        public async Task<List<Loan>> GetActiveLoans()
        {
            var loans = await _context.Loans
                .Where(x => x.ReturnDate == null)
                .ToListAsync();

            return loans;
        }

        public async Task<List<Loan>> GetAllAsync()
        {
            var loans = await _context.Loans
                .Include(x => x.Book)
                .Include(x => x.Reader)
                .ToListAsync();

            return loans;
        }

        public async Task<List<Loan>> GetReaderLoans(Guid readerId)
        {
            var loans = await _context.Loans
                .Where(x => x.ReaderId == readerId)
                .ToListAsync();

            return loans;
        }

        public async Task<Loan> ReturnBook(Guid loanId)
        {
            //Leia laenutus loanId järgi.
            var loan = await _context.Loans
                .FirstOrDefaultAsync(x => x.Id == loanId);

            //Kontrolli, kas laenutus eksisteerib.
            if (loan == null) 
            {
                throw new InvalidOperationException("Laenu ei leitud");
            }


            //Kontrolli, kas raamat on juba tagastatud(ReturnDate != null).

            if (loan.ReturnDate != null)
            {
                throw new InvalidOperationException("Raamat on juba tagastatud");
            }
            //Leia laenutusega seotud raamat.

            var book = await _context.Books
                .FirstOrDefaultAsync(x => x.Id == loan.BookId);


            //Määra ReturnDate = DateTime.Now.
            if (book == null)
            {
                throw new InvalidOperationException("Raamatut ei leitud");
            } 

            loan.ReturnDate = DateTime.Now;
            //Muuda raamatu IsAvailable = true
            book.IsAvailable = true;
            //Salvesta muudatused.
            await _context.SaveChangesAsync();
            //Tagasta laenutus.
            return loan;
        }
        public async Task<List<Loan>> GetLoansByReader(Guid readerId)
        {
            var loans = await _context.Loans
                .Include(x => x.Book)
                .Include(x => x.Reader)
                .Where(x => x.ReaderId== readerId)
                .ToListAsync();

            return loans;
        }
    }
}
