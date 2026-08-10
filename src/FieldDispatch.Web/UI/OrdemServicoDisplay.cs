using FieldDispatch.Domain.Enums;

namespace FieldDispatch.Web.UI;

/// <summary>Display labels and CSS classes for the OrdemServico enums, used by every screen that shows work orders.</summary>
public static class OrdemServicoDisplay
{
    public static string Rotulo(this StatusOrdemServico status) => status switch
    {
        StatusOrdemServico.Aberta => "Open",
        StatusOrdemServico.Atribuida => "Assigned",
        StatusOrdemServico.EmAndamento => "In Progress",
        StatusOrdemServico.Concluida => "Completed",
        StatusOrdemServico.Cancelada => "Cancelled",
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
        Prioridade.Baixa => "Low",
        Prioridade.Normal => "Normal",
        Prioridade.Alta => "High",
        Prioridade.Urgente => "Urgent",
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
        TipoServico.Instalacao => "Installation",
        TipoServico.Manutencao => "Maintenance",
        TipoServico.Reparo => "Repair",
        TipoServico.Vistoria => "Inspection",
        TipoServico.Desativacao => "Deactivation",
        _ => tipo.ToString()
    };
}
