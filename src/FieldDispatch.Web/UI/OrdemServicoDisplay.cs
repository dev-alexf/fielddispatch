using FieldDispatch.Domain.Enums;

namespace FieldDispatch.Web.UI;

/// <summary>Rótulos em português e classes CSS para os enums de OrdemServico, usados por todas as telas que exibem OSs.</summary>
public static class OrdemServicoDisplay
{
    public static string Rotulo(this StatusOrdemServico status) => status switch
    {
        StatusOrdemServico.Aberta => "Aberta",
        StatusOrdemServico.Atribuida => "Atribuída",
        StatusOrdemServico.EmAndamento => "Em andamento",
        StatusOrdemServico.Concluida => "Concluída",
        StatusOrdemServico.Cancelada => "Cancelada",
        _ => status.ToString()
    };

    public static string CssClass(this StatusOrdemServico status) => status switch
    {
        StatusOrdemServico.Aberta => "badge--status-aberta",
        StatusOrdemServico.Atribuida => "badge--status-atribuida",
        StatusOrdemServico.EmAndamento => "badge--status-andamento",
        StatusOrdemServico.Concluida => "badge--status-concluida",
        StatusOrdemServico.Cancelada => "badge--status-cancelada",
        _ => ""
    };

    public static string Rotulo(this Prioridade prioridade) => prioridade switch
    {
        Prioridade.Baixa => "Baixa",
        Prioridade.Normal => "Normal",
        Prioridade.Alta => "Alta",
        Prioridade.Urgente => "Urgente",
        _ => prioridade.ToString()
    };

    public static string CssClass(this Prioridade prioridade) => prioridade switch
    {
        Prioridade.Baixa => "priority-tag--baixa",
        Prioridade.Normal => "priority-tag--normal",
        Prioridade.Alta => "priority-tag--alta",
        Prioridade.Urgente => "priority-tag--urgente",
        _ => ""
    };

    public static string FormatarDuracao(this TimeSpan? duracao)
    {
        if (!duracao.HasValue)
            return "—";

        var d = duracao.Value;
        if (d.TotalDays >= 1)
            return $"{(int)d.TotalDays}d {d.Hours}h";
        if (d.TotalHours >= 1)
            return $"{(int)d.TotalHours}h {d.Minutes}min";
        return $"{d.Minutes}min";
    }

    public static string Rotulo(this TipoServico tipo) => tipo switch
    {
        TipoServico.Instalacao => "Instalação",
        TipoServico.Manutencao => "Manutenção",
        TipoServico.Reparo => "Reparo",
        TipoServico.Vistoria => "Vistoria",
        TipoServico.Desativacao => "Desativação",
        _ => tipo.ToString()
    };
}
