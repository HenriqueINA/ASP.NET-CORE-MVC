using System.ComponentModel.DataAnnotations;
namespace EmployeesManagement.Models
{
  public class Section
  {
    public int Id { get; set; }
    [Required(ErrorMessage = "O nome é obrigatório.")]
    [StringLength(100, MinimumLength = 3)]
    public string Cargo { get; set; } = string.Empty;
    public bool Activo { get; set; } = false;
  }
}