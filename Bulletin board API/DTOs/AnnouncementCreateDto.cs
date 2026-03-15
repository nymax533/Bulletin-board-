using System.ComponentModel.DataAnnotations;

namespace Bulletin_board_API.DTOs;

public class AnnouncementCreateDto
{
    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    [Required]
    public bool Status { get; set; }

    [MaxLength(100)]
    public string Category { get; set; } = string.Empty;

    [MaxLength(100)]
    public string SubCategory { get; set; } = string.Empty;
}
