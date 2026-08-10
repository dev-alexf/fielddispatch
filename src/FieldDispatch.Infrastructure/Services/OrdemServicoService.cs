using FieldDispatch.Domain.Entities;
using FieldDispatch.Domain.Enums;
using FieldDispatch.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FieldDispatch.Infrastructure.Services;

public record OrdemServicoFiltro(string? Busca = null, StatusOrdemServico? Status = null, TipoServico? Tipo = null, Prioridade? Prioridade = null);

public record DesempenhoTecnico(string TecnicoNome, int QuantidadeConcluidas, TimeSpan? TempoRespostaMedio, TimeSpan? TempoExecucaoMedio);

public class OrdemServicoService(IDbContextFactory<FieldDispatchDbContext> dbContextFactory)
{
    public async Task<List<OrdemServico>> ListAsync(OrdemServicoFiltro? filtro = null)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync();

        var query = db.OrdensServico
            .AsNoTracking()
            .Include(o => o.Cliente)
            .Include(o => o.Tecnico)
            .AsQueryable();

        if (filtro is not null)
        {
            if (!string.IsNullOrWhiteSpace(filtro.Busca))
            {
                var termo = $"%{filtro.Busca.Trim()}%";
                query = query.Where(o => EF.Functions.ILike(o.Numero, termo) || EF.Functions.ILike(o.Cliente.Nome, termo));
            }

            if (filtro.Status.HasValue)
                query = query.Where(o => o.Status == filtro.Status.Value);

            if (filtro.Tipo.HasValue)
                query = query.Where(o => o.Tipo == filtro.Tipo.Value);

            if (filtro.Prioridade.HasValue)
                query = query.Where(o => o.Prioridade == filtro.Prioridade.Value);
        }

        return await query.OrderByDescending(o => o.CriadaEm).ToListAsync();
    }

    public async Task<OrdemServico?> GetByIdAsync(int id)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync();
        return await db.OrdensServico
            .AsNoTracking()
            .Include(o => o.Cliente)
            .Include(o => o.Tecnico)
            .FirstOrDefaultAsync(o => o.Id == id);
    }

    public async Task<OrdemServico> CreateAsync(int clienteId, TipoServico tipo, Prioridade prioridade, string descricao)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync();

        var ordem = new OrdemServico
        {
            Numero = await GerarProximoNumeroAsync(db),
            ClienteId = clienteId,
            Tipo = tipo,
            Prioridade = prioridade,
            Descricao = descricao
        };

        db.OrdensServico.Add(ordem);
        await db.SaveChangesAsync();
        return ordem;
    }

    /// <summary>Atualiza apenas os dados descritivos da OS. Cliente, técnico e status são geridos pelo painel de despacho.</summary>
    public async Task UpdateAsync(int id, TipoServico tipo, Prioridade prioridade, string descricao)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync();
        var ordem = await db.OrdensServico.FindAsync(id) ?? throw new InvalidOperationException("Ordem de serviço não encontrada.");

        ordem.Tipo = tipo;
        ordem.Prioridade = prioridade;
        ordem.Descricao = descricao;

        await db.SaveChangesAsync();
    }

    public async Task CancelarAsync(int id)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync();
        var ordem = await db.OrdensServico.FindAsync(id) ?? throw new InvalidOperationException("Ordem de serviço não encontrada.");

        ordem.Cancelar();
        await db.SaveChangesAsync();
    }

    /// <summary>Lista as OSs que ainda demandam ação do despacho (todos os status exceto Concluída e Cancelada).</summary>
    public async Task<List<OrdemServico>> ListAbertasAsync()
    {
        await using var db = await dbContextFactory.CreateDbContextAsync();

        var ordens = await db.OrdensServico
            .AsNoTracking()
            .Include(o => o.Cliente)
            .Include(o => o.Tecnico)
            .Where(o => o.Status != StatusOrdemServico.Concluida && o.Status != StatusOrdemServico.Cancelada)
            .ToListAsync();

        // Ordenado em memória: Prioridade é persistida como string (mais legível no banco),
        // então ORDER BY no SQL seguiria ordem alfabética em vez da severidade real do enum.
        return [.. ordens
            .OrderByDescending(o => o.Prioridade)
            .ThenBy(o => o.CriadaEm)];
    }

    public async Task AtribuirTecnicoAsync(int ordemId, int tecnicoId)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync();
        var ordem = await db.OrdensServico.FindAsync(ordemId) ?? throw new InvalidOperationException("Ordem de serviço não encontrada.");

        ordem.AtribuirTecnico(tecnicoId);
        await db.SaveChangesAsync();
    }

    public async Task IniciarAtendimentoAsync(int ordemId)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync();
        var ordem = await db.OrdensServico.FindAsync(ordemId) ?? throw new InvalidOperationException("Ordem de serviço não encontrada.");

        ordem.IniciarAtendimento();
        await db.SaveChangesAsync();
    }

    public async Task ConcluirAsync(int ordemId, string? observacoesFechamento)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync();
        var ordem = await db.OrdensServico.FindAsync(ordemId) ?? throw new InvalidOperationException("Ordem de serviço não encontrada.");

        ordem.Concluir(observacoesFechamento);
        await db.SaveChangesAsync();
    }

    /// <summary>Quantidade de OSs concluídas por técnico e as médias de tempo de resposta (Atribuída→Iniciada) e de execução (Iniciada→Concluída).</summary>
    public async Task<List<DesempenhoTecnico>> DesempenhoPorTecnicoAsync()
    {
        await using var db = await dbContextFactory.CreateDbContextAsync();

        var concluidas = await db.OrdensServico
            .AsNoTracking()
            .Include(o => o.Tecnico)
            .Where(o => o.Status == StatusOrdemServico.Concluida && o.TecnicoId != null)
            .ToListAsync();

        return [.. concluidas
            .GroupBy(o => o.TecnicoId!.Value)
            .Select(g => new DesempenhoTecnico(
                g.First().Tecnico!.Nome,
                g.Count(),
                MediaOuNulo(g.Select(o => o.TempoResposta)),
                MediaOuNulo(g.Select(o => o.TempoExecucao))))
            .OrderByDescending(d => d.QuantidadeConcluidas)
            .ThenBy(d => d.TecnicoNome)];
    }

    private static TimeSpan? MediaOuNulo(IEnumerable<TimeSpan?> tempos)
    {
        var ticks = tempos.Where(t => t.HasValue).Select(t => t!.Value.Ticks).ToList();
        return ticks.Count == 0 ? null : TimeSpan.FromTicks((long)ticks.Average());
    }

    private static async Task<string> GerarProximoNumeroAsync(FieldDispatchDbContext db)
    {
        var ano = DateTime.UtcNow.Year;
        var prefixo = $"WO-{ano}-";

        var quantidadeNoAno = await db.OrdensServico.CountAsync(o => o.Numero.StartsWith(prefixo));
        return $"{prefixo}{quantidadeNoAno + 1:D4}";
    }
}
