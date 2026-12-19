using System.ComponentModel.DataAnnotations;

namespace HeatExchangeMvc.Models;

public class SavedCalculation
{
    public int Id { get; set; }
    [MaxLength(100)] public string Name { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public string InputJson { get; set; } = "";
    public string ResultJson { get; set; } = "";
    public string UserId { get; set; } = "";
}
