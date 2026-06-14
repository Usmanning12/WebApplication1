namespace WebApplication1.Models;

using System.ComponentModel.DataAnnotations;

public class Application
{
    public int Id { get; set; }

    [Required]
    public string Company { get; set; } = string.Empty;

    [Required]
    public string Position { get; set; } = string.Empty;

    public ApplicationStatus Status { get; set; } = application.Status = ApplicationStatus.Applied;

    public DateTime AppliedDate { get; set; } = DateTime.UtcNow;
}

public class application
{
    public static ApplicationStatus Status { get; set; }
}
