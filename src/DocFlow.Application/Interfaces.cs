
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DocFlow.Domain;

namespace DocFlow.Application
{
    public interface IDocumentRepository
    {
        Task<IEnumerable<Document>> GetAllAsync();
        Task<Document?> GetByIdAsync(Guid id);
        Task AddAsync(Document doc);
        Task SaveChangesAsync();
    }
}
