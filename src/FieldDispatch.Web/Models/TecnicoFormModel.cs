using System.ComponentModel.DataAnnotations;

namespace FieldDispatch.Web.Models;

public class TecnicoFormModel
{
    [Required(ErrorMessage = "Enter the technician's name.")]
    [MaxLength(200)]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "Enter the employee ID.")]
    [MaxLength(20)]
    public string Documento { get; set; } = string.Empty;

    [Required(ErrorMessage = "Enter a contact phone number.")]
    [MaxLength(20)]
    public string Telefone { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "Invalid email address.")]
    [MaxLength(200)]
    public string? Email { get; set; }

    public bool Ativo { get; set; } = true;
}
