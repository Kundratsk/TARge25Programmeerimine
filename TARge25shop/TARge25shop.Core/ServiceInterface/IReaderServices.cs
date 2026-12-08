using System;
using System.Collections.Generic;
using System.Text;
using TARge25shop.Core.Domain;
using TARge25shop.Core.Dto;

namespace TARge25shop.Core.ServiceInterface
{
    public interface IReaderServices
    {
        Task<Reader> Create(ReaderDto dto);
        Task<Reader?> Update(ReaderDto dto);
        Task<Reader?> DetailAsync(Guid id);
        Task<Reader?> Delete(Guid id);
        Task<List<Reader>> GetAllAsync();

    }
}
