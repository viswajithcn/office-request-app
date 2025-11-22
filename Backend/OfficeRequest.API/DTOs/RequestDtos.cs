using System.ComponentModel.DataAnnotations;

namespace OfficeRequest.API.DTOs
{
    public class RequestDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string UserFullName { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Category { get; set; }
        public int Quantity { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime RequestedAt { get; set; }
        public DateTime? ReviewedAt { get; set; }
        public int? ReviewedBy { get; set; }
        public string? ReviewerName { get; set; }
        public string? ReviewComments { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    public class CreateRequestDto
    {
        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        [MaxLength(50)]
        public string? Category { get; set; }

        [Required]
        [Range(1, 1000)]
        public int Quantity { get; set; } = 1;
    }

    public class UpdateRequestDto
    {
        [MaxLength(200)]
        public string? Title { get; set; }

        public string? Description { get; set; }

        [MaxLength(50)]
        public string? Category { get; set; }

        [Range(1, 1000)]
        public int? Quantity { get; set; }
    }

    public class ReviewRequestDto
    {
        [Required]
        public string Status { get; set; } = string.Empty; // "Approved" or "Rejected"

        public string? ReviewComments { get; set; }
    }
}
