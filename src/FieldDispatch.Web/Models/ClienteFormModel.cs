using System.ComponentModel.DataAnnotations;

namespace FieldDispatch.Web.Models;

public class ClienteFormModel
{
    [Required(ErrorMessage = "Informe o nome ou razão social.")]
    [MaxLength(200)]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe o CPF ou CNPJ.")]
    [MaxLength(20)]
    public string Documento { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe um telefone de contato.")]
    [MaxLength(20)]
    public string Telefone { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "E-mail inválido.")]
    [MaxLength(200)]
    public string? Email { get; set; }

    [Required(ErrorMessage = "Informe o logradouro.")]
    [MaxLength(200)]
    public string Logradouro { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe o número.")]
    [MaxLength(20)]
    public string Numero { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? Complemento { get; set; }

    [Required(ErrorMessage = "Informe o bairro.")]
    [MaxLength(100)]
    public string Bairro { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe a cidade.")]
    [MaxLength(100)]
    public string Cidade { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe a UF.")]
    [MaxLength(2, ErrorMessage = "Use a sigla da UF (2 letras).")]
    public string Uf { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe o CEP.")]
    [MaxLength(9)]
    public string Cep { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string? Observacoes { get; set; }

    public bool Ativo { get; set; } = true;
}
