using System.ComponentModel.DataAnnotations;

namespace FieldDispatch.Web.Models;

public class ClienteFormModel
{
    [Required(ErrorMessage = "Enter the name or company.")]
    [MaxLength(200)]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "Enter the account number.")]
    [MaxLength(20)]
    public string Documento { get; set; } = string.Empty;

    [Required(ErrorMessage = "Enter a contact phone number.")]
    [MaxLength(20)]
    public string Telefone { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "Invalid email address.")]
    [MaxLength(200)]
    public string? Email { get; set; }

    [Required(ErrorMessage = "Enter the street.")]
    [MaxLength(200)]
    public string Logradouro { get; set; } = string.Empty;

    [Required(ErrorMessage = "Enter the number.")]
    [MaxLength(20)]
    public string Numero { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? Complemento { get; set; }

    [Required(ErrorMessage = "Enter the neighborhood.")]
    [MaxLength(100)]
    public string Bairro { get; set; } = string.Empty;

    [Required(ErrorMessage = "Enter the city.")]
    [MaxLength(100)]
    public string Cidade { get; set; } = string.Empty;

    [Required(ErrorMessage = "Enter the state.")]
    [MaxLength(2, ErrorMessage = "Use the 2-letter state code.")]
    public string Uf { get; set; } = string.Empty;

    [Required(ErrorMessage = "Enter the ZIP code.")]
    [MaxLength(9)]
    public string Cep { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string? Observacoes { get; set; }

    public bool Ativo { get; set; } = true;
}
