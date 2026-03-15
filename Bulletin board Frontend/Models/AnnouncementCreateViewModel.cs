using System.ComponentModel.DataAnnotations;

namespace Bulletin_board_Frontend.Models;

public class AnnouncementCreateViewModel
{
    [Required]
    [Display(Name = "Назва")]
    public string Title { get; set; } = string.Empty;
    
    [Required]
    [Display(Name = "Опис")]
    public string Description { get; set; } = string.Empty;
    
    [Display(Name = "Статус")]
    public bool Status { get; set; } = true;
    
    [Required]
    [Display(Name = "Категорія")]
    public string Category { get; set; } = string.Empty;
    
    [Required]
    [Display(Name = "Підкатегорія")]
    public string SubCategory { get; set; } = string.Empty;
}