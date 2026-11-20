using System.ComponentModel.DataAnnotations;

namespace Domain.Models;

public class Doctor
{
    public int Id { get; set; }

    [MaxLength(100)]
    public string FullName { get; set; }

    [MaxLength(100)]
    public string Specialty { get; set; }
    public bool Isactive { get; set; } = true;
    public DateOnly Hiredat { get; set; }
}
