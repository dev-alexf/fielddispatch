using FieldDispatch.Domain.ValueObjects;

namespace FieldDispatch.Domain.Entities;

public class Cliente
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Documento { get; set; } = string.Empty;
    public string Telefone { get; set; } = string.Empty;
    public string? Email { get; set; }
    public Endereco Endereco { get; set; } = null!;

    /// <summary>
    /// Informações de acesso ao local (animais, portão, senha do painel, contato alternativo)
    /// que o técnico precisa consultar antes de atender a ordem de serviço.
    /// </summary>
    public string? Observacoes { get; set; }

    public bool Ativo { get; set; } = true;
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;

    public ICollection<OrdemServico> OrdensServico { get; set; } = new List<OrdemServico>();
}
