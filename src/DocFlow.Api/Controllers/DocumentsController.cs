
using Microsoft.AspNetCore.Mvc;
using DocFlow.Application;
using DocFlow.Domain;

namespace DocFlow.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DocumentsController : ControllerBase
    {
        private readonly IDocumentRepository _repo;
        public DocumentsController(IDocumentRepository repo) { _repo = repo; }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var list = await _repo.GetAllAsync();
            return Ok(list);
        }

        [HttpPost]
		public async Task<IActionResult> Create([FromBody] DocumentCreateDto dto)
		{
			var doc = new Document
			{
				Id = Guid.NewGuid(),
				Title = dto.Title,
				Description = dto.Description,
				Status = DocumentStatus.Draft,
				OwnerId = dto.OwnerId,
				CreatedAt = DateTime.UtcNow
			};
			await _repo.AddAsync(doc);
			await _repo.SaveChangesAsync();
			return CreatedAtAction(nameof(Get), new { id = doc.Id }, doc);
		}

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(System.Guid id)
        {
            var doc = await _repo.GetByIdAsync(id);
            if (doc == null) return NotFound();
            return Ok(doc);
        }
    }
}
