using FieldDispatch.Domain.Enums;

namespace FieldDispatch.Domain.Entities;

public class OrdemServico
{
    public int Id { get; set; }
    public string Numero { get; set; } = string.Empty;

    public int ClienteId { get; set; }
    public Cliente Cliente { get; set; } = null!;

    public int? TecnicoId { get; set; }
    public Tecnico? Tecnico { get; set; }

    public TipoServico Tipo { get; set; }
    public Prioridade Prioridade { get; set; }
    public StatusOrdemServico Status { get; set; } = StatusOrdemServico.Aberta;

    public string Descricao { get; set; } = string.Empty;
    public string? ObservacoesFechamento { get; set; }

    public DateTime CriadaEm { get; set; } = DateTime.UtcNow;
    public DateTime? AtribuidaEm { get; set; }
    public DateTime? IniciadaEm { get; set; }
    public DateTime? ConcluidaEm { get; set; }

    /// <summary>Tempo de resposta: intervalo entre a atribuição ao técnico e o início do atendimento.</summary>
    public TimeSpan? TempoResposta => IniciadaEm is not null && AtribuidaEm is not null
        ? IniciadaEm - AtribuidaEm
        : null;

    /// <summary>Tempo de execução: intervalo entre o início do atendimento e a conclusão.</summary>
    public TimeSpan? TempoExecucao => ConcluidaEm is not null && IniciadaEm is not null
        ? ConcluidaEm - IniciadaEm
        : null;

    public void AtribuirTecnico(int tecnicoId)
    {
        if (Status is StatusOrdemServico.Concluida or StatusOrdemServico.Cancelada)
            throw new InvalidOperationException($"Não é possível atribuir técnico a uma OS com status {Status}.");

        TecnicoId = tecnicoId;
        Status = StatusOrdemServico.Atribuida;
        AtribuidaEm = DateTime.UtcNow;
    }

    public void IniciarAtendimento()
    {
        if (Status != StatusOrdemServico.Atribuida)
            throw new InvalidOperationException("Só é possível iniciar o atendimento de uma OS atribuída.");

        Status = StatusOrdemServico.EmAndamento;
        IniciadaEm = DateTime.UtcNow;
    }

    public void Concluir(string? observacoesFechamento = null)
    {
        if (Status != StatusOrdemServico.EmAndamento)
            throw new InvalidOperationException("Só é possível concluir uma OS em andamento.");

        Status = StatusOrdemServico.Concluida;
        ConcluidaEm = DateTime.UtcNow;
        ObservacoesFechamento = observacoesFechamento;
    }

    public void Cancelar()
    {
        if (Status is StatusOrdemServico.Concluida or StatusOrdemServico.Cancelada)
            throw new InvalidOperationException($"Não é possível cancelar uma OS com status {Status}.");

        Status = StatusOrdemServico.Cancelada;
    }
}
