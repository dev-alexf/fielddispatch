using FieldDispatch.Domain.Entities;
using FieldDispatch.Domain.Enums;
using FieldDispatch.Domain.ValueObjects;
using FieldDispatch.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FieldDispatch.Infrastructure.Seed;

public static class DataSeeder
{
    public static async Task SeedAsync(FieldDispatchDbContext dbContext)
    {
        if (await dbContext.Clientes.AnyAsync())
            return;

        var clientes = new List<Cliente>
        {
            new()
            {
                Nome = "Willow Creek HOA",
                Documento = "ACCT-100234",
                Telefone = "(555) 340-7890",
                Email = "hoa@willowcreekhoa.com",
                Endereco = new Endereco("Willow Creek Blvd", "450", "Gate House", "Downtown", "Austin", "TX", "78701"),
                Observacoes = "Enter through the gate house. Announce arrival to the gate attendant. Alarm panel is in the security office — code is with the HOA manager, Diane Foster."
            },
            new()
            {
                Nome = "Michael Anderson",
                Documento = "ACCT-100112",
                Telefone = "(555) 876-5432",
                Email = "michael.anderson@email.com",
                Endereco = new Endereco("Sunset Trail", "1120", "Apt 62", "North Loop", "Austin", "TX", "78751"),
                Observacoes = "Medium-sized dog in the backyard (Duke — friendly but barks a lot). Ring the doorbell twice."
            },
            new()
            {
                Nome = "Wellness Corner Pharmacy",
                Documento = "ACCT-100445",
                Telefone = "(555) 223-4455",
                Email = "contact@wellnesscornerrx.com",
                Endereco = new Endereco("Congress Ave", "2073", "Suite 3", "East Austin", "Austin", "TX", "78702"),
                Observacoes = "Business hours only (8am-7pm). Alternate contact: store manager Fernanda, (555) 912-3456."
            },
            new()
            {
                Nome = "Align Pilates Studio",
                Documento = "ACCT-100678",
                Telefone = "(555) 334-5566",
                Email = "billing@alignpilatesatx.com",
                Endereco = new Endereco("Harmony Lane", "215", null, "Zilker", "Austin", "TX", "78704"),
                Observacoes = null
            },
            new()
            {
                Nome = "Rachel Sullivan",
                Documento = "ACCT-100557",
                Telefone = "(555) 976-5432",
                Email = "rachel.sullivan@email.com",
                Endereco = new Endereco("Sunflower Dr", "88", "Unit 2", "Old Town", "Round Rock", "TX", "78664"),
                Observacoes = "Electric gate is broken — enter through the side path. Two cats roam free in the backyard."
            },
            new()
            {
                Nome = "Northside Auto Parts",
                Documento = "ACCT-100889",
                Telefone = "(555) 445-6677",
                Email = "management@northsideautoparts.com",
                Endereco = new Endereco("Interstate Loop", "12", "Building B", "Industrial District", "Pflugerville", "TX", "78660"),
                Observacoes = "Check in at the entrance guard shack. Alarm panel is older — technician should bring a flathead screwdriver for the cabinet."
            },
            new()
            {
                Nome = "Robert Carlson",
                Documento = "ACCT-100223",
                Telefone = "(555) 654-3210",
                Email = null,
                Endereco = new Endereco("Palm St", "310", null, "Buttercup Creek", "Cedar Park", "TX", "78613"),
                Observacoes = "Elderly customer, prefers to be reached on his landline: (555) 303-4455. His daughter (Camille) has a spare key in case he's not home."
            },
            new()
            {
                Nome = "Golden Crust Bakery",
                Documento = "ACCT-100991",
                Telefone = "(555) 566-7788",
                Email = "orders@goldencrustbakery.com",
                Endereco = new Endereco("Main St", "3400", "Suite 1", "Old Town", "Georgetown", "TX", "78628"),
                Observacoes = "Service before 7am or after 8pm only, outside customer rush hours."
            }
        };

        await dbContext.Clientes.AddRangeAsync(clientes);

        var tecnicos = new List<Tecnico>
        {
            new() { Nome = "James Mitchell", Documento = "EMP-1001", Telefone = "(555) 111-2222", Email = "james.mitchell@fielddispatch.com" },
            new() { Nome = "Ashley Turner", Documento = "EMP-1002", Telefone = "(555) 222-3333", Email = "ashley.turner@fielddispatch.com" },
            new() { Nome = "Marcus Johnson", Documento = "EMP-1003", Telefone = "(555) 333-4444", Email = "marcus.johnson@fielddispatch.com" },
            new() { Nome = "Emily Carter", Documento = "EMP-1004", Telefone = "(555) 444-5555", Email = "emily.carter@fielddispatch.com" },
            new() { Nome = "Brian Walsh", Documento = "EMP-1005", Telefone = "(555) 555-6666", Email = null, Ativo = false }
        };

        await dbContext.Tecnicos.AddRangeAsync(tecnicos);
        await dbContext.SaveChangesAsync();

        var random = new Random(42);
        var descricoesPorTipo = new Dictionary<TipoServico, string[]>
        {
            [TipoServico.Instalacao] = ["Install 4-zone alarm panel with motion sensors", "Install 4-camera CCTV kit with DVR", "Install door contact sensor on the main gate"],
            [TipoServico.Manutencao] = ["Semi-annual preventive maintenance on alarm panel", "Replace backup battery", "Clean and adjust outdoor cameras"],
            [TipoServico.Reparo] = ["Motion sensor triggering false alarms", "Alarm panel not communicating with the monitoring center", "Hallway camera showing no video signal"],
            [TipoServico.Vistoria] = ["Insurance-requested technical inspection", "Post-outage functionality check"],
            [TipoServico.Desativacao] = ["System deactivation due to contract termination", "Equipment removal at customer's request"]
        };

        var ordens = new List<OrdemServico>();
        var contador = 1;

        for (var i = 0; i < 40; i++)
        {
            var cliente = clientes[random.Next(clientes.Count)];
            var tipo = Enum.GetValues<TipoServico>()[random.Next(Enum.GetValues<TipoServico>().Length)];
            var prioridade = Enum.GetValues<Prioridade>()[random.Next(Enum.GetValues<Prioridade>().Length)];
            var descricao = descricoesPorTipo[tipo][random.Next(descricoesPorTipo[tipo].Length)];
            var criadaEm = DateTime.UtcNow.AddDays(-random.Next(1, 60)).AddHours(-random.Next(0, 24));

            var ordem = new OrdemServico
            {
                Numero = $"WO-{DateTime.UtcNow.Year}-{contador++:D4}",
                Cliente = cliente,
                Tipo = tipo,
                Prioridade = prioridade,
                Descricao = descricao,
                CriadaEm = criadaEm
            };

            // Spreads work orders across the flow's stages so the dispatch board and report have variety to show.
            var estagio = random.Next(0, 100);
            var tecnicosAtivos = tecnicos.Where(t => t.Ativo).ToList();

            if (estagio < 15)
            {
                // Stays Aberta (Open), unassigned.
            }
            else if (estagio < 30)
            {
                var tecnico = tecnicosAtivos[random.Next(tecnicosAtivos.Count)];
                ordem.Tecnico = tecnico;
                ordem.TecnicoId = tecnico.Id;
                ordem.Status = StatusOrdemServico.Atribuida;
                ordem.AtribuidaEm = criadaEm.AddHours(random.Next(1, 12));
            }
            else if (estagio < 45)
            {
                var tecnico = tecnicosAtivos[random.Next(tecnicosAtivos.Count)];
                ordem.Tecnico = tecnico;
                ordem.TecnicoId = tecnico.Id;
                ordem.AtribuidaEm = criadaEm.AddHours(random.Next(1, 12));
                ordem.Status = StatusOrdemServico.EmAndamento;
                ordem.IniciadaEm = ordem.AtribuidaEm.Value.AddHours(random.Next(1, 8));
            }
            else if (estagio < 90)
            {
                var tecnico = tecnicosAtivos[random.Next(tecnicosAtivos.Count)];
                ordem.Tecnico = tecnico;
                ordem.TecnicoId = tecnico.Id;
                ordem.AtribuidaEm = criadaEm.AddHours(random.Next(1, 12));
                ordem.IniciadaEm = ordem.AtribuidaEm.Value.AddHours(random.Next(1, 8));
                ordem.Status = StatusOrdemServico.Concluida;
                ordem.ConcluidaEm = ordem.IniciadaEm.Value.AddHours(random.Next(1, 6));
                ordem.ObservacoesFechamento = "Service completed without incident. System tested and working.";
            }
            else
            {
                ordem.Status = StatusOrdemServico.Cancelada;
            }

            ordens.Add(ordem);
        }

        await dbContext.OrdensServico.AddRangeAsync(ordens);
        await dbContext.SaveChangesAsync();
    }
}
