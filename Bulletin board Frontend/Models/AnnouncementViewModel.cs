using System.ComponentModel.DataAnnotations;

namespace Bulletin_board_Frontend.Models;

public class AnnouncementViewModel
{
    public int Id { get; set; }
    
    [Display(Name = "Назва")]
    public string Title { get; set; } = string.Empty;
    
    [Display(Name = "Опис")]
    public string Description { get; set; } = string.Empty;
    
    [Display(Name = "Дата створення")]
    public DateTime CreatedDate { get; set; }
    
    [Display(Name = "Статус")]
    public bool Status { get; set; }
    
    [Display(Name = "Категорія")]
    public string Category { get; set; } = string.Empty;
    
    [Display(Name = "Підкатегорія")]
    public string SubCategory { get; set; } = string.Empty;
}