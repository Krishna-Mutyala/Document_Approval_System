
using System;

namespace DocFlow.Domain
{
    public enum DocumentStatus { Draft, PendingApproval, Approved, Rejected }

    public class User
    {
        public Guid Id { get; set; }
        public string? Username { get; set; }
        public string? Email { get; set; }
        public string? Role { get; set; } // Admin / Approver / Submitter
        public string? PasswordHash { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class Document
    {
        public Guid Id { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public DocumentStatus Status { get; set; }
        public Guid OwnerId { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class DocumentVersion
    {
        public Guid Id { get; set; }
        public Guid DocumentId { get; set; }
        public string? FilePath { get; set; }
        public Guid UploadedBy { get; set; }
        public DateTime UploadedAt { get; set; }
    }
}
