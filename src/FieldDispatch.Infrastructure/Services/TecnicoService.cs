using FieldDispatch.Domain.Entities;
using FieldDispatch.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FieldDispatch.Infrastructure.Services;

public class TecnicoService(IDbContextFactory<FieldDispatchDbContext> dbContextFactory)
{
    public async Task<List<Tecnico>> ListAsync(string? busca = null)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync();

        var query = db.Tecnicos.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(busca))
        {
            var termo = $"%{busca.Trim()}%";
            query = query.Where(t => EF.Functions.ILike(t.Nome, termo) || EF.Functions.ILike(t.Documento, termo));
        }

        return await query.OrderBy(t => t.Nome).ToListAsync();
    }

    public async Task<List<Tecnico>> ListAtivosAsync()
    {
        await using var db = await dbContextFactory.CreateDbContextAsync();
        return await db.Tecnicos.AsNoTracking().Where(t => t.Ativo).OrderBy(t => t.Nome).ToListAsync();
    }

    public async Task<Tecnico?> GetByIdAsync(int id)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync();
        return await db.Tecnicos.AsNoTracking().FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task<Tecnico> CreateAsync(Tecnico tecnico)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync();
        db.Tecnicos.Add(tecnico);
        await db.SaveChangesAsync();
        return tecnico;
    }

    public async Task UpdateAsync(Tecnico tecnico)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync();
        db.Tecnicos.Update(tecnico);
        await db.SaveChangesAsync();
    }

    /// <returns>false quando o técnico possui ordens de serviço vinculadas e não pode ser excluído.</returns>
    public async Task<bool> DeleteAsync(int id)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync();

        var temOrdensVinculadas = await db.OrdensServico.AnyAsync(o => o.TecnicoId == id);
        if (temOrdensVinculadas)
            return false;

        var tecnico = await db.Tecnicos.FindAsync(id);
        if (tecnico is null)
            return false;

        db.Tecnicos.Remove(tecnico);
        await db.SaveChangesAsync();
        return true;
    }
}
