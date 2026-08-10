namespace FieldDispatch.Domain.Entities;

public class Tecnico
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Documento { get; set; } = string.Empty;
    public string Telefone { get; set; } = string.Empty;
    public string? Email { get; set; }
    public bool Ativo { get; set; } = true;

    public ICollection<OrdemServico> OrdensServico { get; set; } = new List<OrdemServico>();
}
