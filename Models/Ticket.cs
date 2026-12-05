namespace HelpDeskPro.Models;
using System.ComponentModel.DataAnnotations;
public class Ticket
{
    public int Id { get; set; }
    [Required]
    [StringLength(100)]
    public string Title { get; set; } = "";
    [Required]
    [StringLength(1000)]
    public string Description { get; set; } = "";
    [Required]
    [StringLength(50)]
    public string Category { get; set; } = "Software";
    [Required]
    [StringLength(20)]
    public string Priority { get; set; } = "Medium";
    [Required]
    [StringLength(20)]
    public string Status { get; set; } = "Open";
    public DateTime CreatedAt { get; set; } =DateTime.UtcNow;
    [StringLength(100)]
    public string? AssignedTechnician { get; set; }
}