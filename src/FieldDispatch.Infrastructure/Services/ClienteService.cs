using FieldDispatch.Domain.Entities;
using FieldDispatch.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FieldDispatch.Infrastructure.Services;

public class ClienteService(IDbContextFactory<FieldDispatchDbContext> dbContextFactory)
{
    public async Task<List<Cliente>> ListAsync(string? busca = null)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync();

        var query = db.Clientes.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(busca))
        {
            var termo = $"%{busca.Trim()}%";
            query = query.Where(c => EF.Functions.ILike(c.Nome, termo) || EF.Functions.ILike(c.Documento, termo));
        }

        return await query.OrderBy(c => c.Nome).ToListAsync();
    }

    public async Task<List<Cliente>> ListAtivosAsync()
    {
        await using var db = await dbContextFactory.CreateDbContextAsync();
        return await db.Clientes.AsNoTracking().Where(c => c.Ativo).OrderBy(c => c.Nome).ToListAsync();
    }

    public async Task<Cliente?> GetByIdAsync(int id)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync();
        return await db.Clientes.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<Cliente> CreateAsync(Cliente cliente)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync();
        db.Clientes.Add(cliente);
        await db.SaveChangesAsync();
        return cliente;
    }

    public async Task UpdateAsync(Cliente cliente)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync();
        db.Clientes.Update(cliente);
        await db.SaveChangesAsync();
    }

    /// <returns>false quando o cliente possui ordens de serviço vinculadas e não pode ser excluído.</returns>
    public async Task<bool> DeleteAsync(int id)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync();

        var temOrdensVinculadas = await db.OrdensServico.AnyAsync(o => o.ClienteId == id);
        if (temOrdensVinculadas)
            return false;

        var cliente = await db.Clientes.FindAsync(id);
        if (cliente is null)
            return false;

        db.Clientes.Remove(cliente);
        await db.SaveChangesAsync();
        return true;
    }
}
