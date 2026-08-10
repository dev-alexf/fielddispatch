using System.ComponentModel.DataAnnotations;

namespace FieldDispatch.Web.Models;

public class TecnicoFormModel
{
    [Required(ErrorMessage = "Informe o nome do técnico.")]
    [MaxLength(200)]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe o CPF.")]
    [MaxLength(20)]
    public string Documento { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe um telefone de contato.")]
    [MaxLength(20)]
    public string Telefone { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "E-mail inválido.")]
    [MaxLength(200)]
    public string? Email { get; set; }

    public bool Ativo { get; set; } = true;
}
