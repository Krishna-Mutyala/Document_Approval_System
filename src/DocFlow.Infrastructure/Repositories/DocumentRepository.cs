
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DocFlow.Application;
using DocFlow.Domain;
using Microsoft.EntityFrameworkCore;
using DocFlow.Infrastructure.EF;

namespace DocFlow.Infrastructure.Repositories
{
    public class DocumentRepository : IDocumentRepository
    {
        private readonly AppDbContext _db;
        public DocumentRepository(AppDbContext db) { _db = db; }

        public async Task AddAsync(Document doc)
        {
            await _db.Documents.AddAsync(doc);
        }

        public async Task<IEnumerable<Document>> GetAllAsync()
        {
            return await _db.Documents.ToListAsync();
        }

        public async Task<Document?> GetByIdAsync(Guid id)
        {
            return await _db.Documents.FindAsync(id);
        }

        public async Task SaveChangesAsync()
        {
            await _db.SaveChangesAsync();
        }
    }
}
