using System;
using System.Collections.Generic;
using System.Text;
using TARge25shop.Core.Domain;

namespace TARge25shop.Core.ServiceInterface
{
    public interface ILoanServices
    {
        Task<Loan?> DetailAsync(Guid Id);
        Task<List<Loan>> GetAllAsync();
        Task<List<Loan>> GetReaderLoans(Guid ReaderId);
        Task<List<Loan>> GetActiveLoans();
        Task<Loan> BorrowBook(Guid bookId, Guid readerId);
        Task<Loan> ReturnBook(Guid loanId);
        Task<List<Loan>> GetLoansByReader(Guid readerId);
    }
}
