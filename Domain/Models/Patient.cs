using System.ComponentModel.DataAnnotations;

namespace Domain.Models;

public class Patient
{
    public int Id { get; set; }
    public string FullName { get; set; }

    [Required]
    [MaxLength(20)]
    [Phone]
    public string Phone { get; set; }
    public DateOnly Birthdate { get; set; }
    public bool Isactive { get; set; }
    public DateTime Createdat { get; set; } = DateTime.Now;
}
