using System.ComponentModel.DataAnnotations;
using FieldDispatch.Domain.Enums;

namespace FieldDispatch.Web.Models;

public class OrdemServicoFormModel
{
    [Range(1, int.MaxValue, ErrorMessage = "Selecione um cliente.")]
    public int ClienteId { get; set; }

    public TipoServico Tipo { get; set; } = TipoServico.Manutencao;

    public Prioridade Prioridade { get; set; } = Prioridade.Normal;

    [Required(ErrorMessage = "Descreva o serviço solicitado.")]
    [MaxLength(2000)]
    public string Descricao { get; set; } = string.Empty;
}
