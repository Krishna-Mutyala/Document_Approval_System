
using System;

namespace DocFlow.Application
{
    public class DocumentCreateDto
    {
        public string? Title { get; set; }
        public string? Description { get; set; }
		public Guid OwnerId { get; set; }
    }
}
