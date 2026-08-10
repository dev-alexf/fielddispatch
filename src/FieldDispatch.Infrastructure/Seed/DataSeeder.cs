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
                Nome = "Condomínio Vila das Acácias",
                Documento = "12.345.678/0001-90",
                Telefone = "(11) 3456-7890",
                Email = "sindico@viladasacacias.com.br",
                Endereco = new Endereco("Rua das Acácias", "450", "Portaria", "Jardim Europa", "São Paulo", "SP", "01449-000"),
                Observacoes = "Acesso pela portaria social. Informar chegada ao porteiro Sr. Nivaldo. Painel de alarme fica na sala de segurança, senha com o síndico."
            },
            new()
            {
                Nome = "Marcos Vinícius Andrade",
                Documento = "234.567.890-11",
                Telefone = "(11) 98765-4321",
                Email = "marcos.andrade@email.com",
                Endereco = new Endereco("Alameda Santos", "1120", "Apto 62", "Jardim Paulista", "São Paulo", "SP", "01418-100"),
                Observacoes = "Cachorro de porte médio no quintal (Thor, é manso mas late bastante). Tocar interfone duas vezes."
            },
            new()
            {
                Nome = "Farmácia Bem Estar Ltda",
                Documento = "98.765.432/0001-11",
                Telefone = "(11) 2233-4455",
                Email = "contato@farmaciabemestar.com.br",
                Endereco = new Endereco("Av. Paulista", "2073", "Loja 3", "Bela Vista", "São Paulo", "SP", "01311-300"),
                Observacoes = "Atendimento apenas em horário comercial (8h-19h). Contato alternativo: gerente Fernanda, (11) 91234-5678."
            },
            new()
            {
                Nome = "Studio Pilates Corpo & Movimento",
                Documento = "45.678.912/0001-23",
                Telefone = "(11) 3344-5566",
                Email = "financeiro@corpomovimento.com.br",
                Endereco = new Endereco("Rua Harmonia", "215", null, "Vila Madalena", "São Paulo", "SP", "05435-000"),
                Observacoes = null
            },
            new()
            {
                Nome = "Renata Souza Lima",
                Documento = "345.678.901-22",
                Telefone = "(11) 97654-3210",
                Email = "renata.slima@email.com",
                Endereco = new Endereco("Rua Girassol", "88", "Casa 2", "Vila Madalena", "São Paulo", "SP", "05433-000"),
                Observacoes = "Portão eletrônico com defeito, entrar pela lateral. Cuidado com dois gatos soltos no quintal."
            },
            new()
            {
                Nome = "Auto Peças Rodovia Norte",
                Documento = "56.789.123/0001-45",
                Telefone = "(11) 4455-6677",
                Email = "gerencia@rodovianorte.com.br",
                Endereco = new Endereco("Rodovia Fernão Dias", "km 12", "Galpão B", "Distrito Industrial", "Guarulhos", "SP", "07034-000"),
                Observacoes = "Solicitar acesso na guarita da entrada. Painel de alarme antigo, técnico deve levar chave de fenda para o gabinete."
            },
            new()
            {
                Nome = "Roberto Carlos Mendes",
                Documento = "456.789.012-33",
                Telefone = "(11) 96543-2109",
                Email = null,
                Endereco = new Endereco("Rua das Palmeiras", "310", null, "Alto de Pinheiros", "São Paulo", "SP", "05461-000"),
                Observacoes = "Cliente idoso, prefere contato por telefone fixo: (11) 3033-4455. Filha (Camila) tem cópia da chave em caso de ausência."
            },
            new()
            {
                Nome = "Padaria Pão Dourado",
                Documento = "67.891.234/0001-56",
                Telefone = "(11) 5566-7788",
                Email = "paodourado@email.com",
                Endereco = new Endereco("Av. Brigadeiro Faria Lima", "3400", "Loja 1", "Itaim Bibi", "São Paulo", "SP", "04538-132"),
                Observacoes = "Atendimento antes das 7h ou após 20h, fora do horário de pico de clientes."
            }
        };

        await dbContext.Clientes.AddRangeAsync(clientes);

        var tecnicos = new List<Tecnico>
        {
            new() { Nome = "Carlos Eduardo Ferreira", Documento = "111.222.333-44", Telefone = "(11) 91111-2222", Email = "carlos.ferreira@fielddispatch.com.br" },
            new() { Nome = "Juliana Aparecida Costa", Documento = "222.333.444-55", Telefone = "(11) 92222-3333", Email = "juliana.costa@fielddispatch.com.br" },
            new() { Nome = "Anderson Luiz Pereira", Documento = "333.444.555-66", Telefone = "(11) 93333-4444", Email = "anderson.pereira@fielddispatch.com.br" },
            new() { Nome = "Fernanda Ribeiro Alves", Documento = "444.555.666-77", Telefone = "(11) 94444-5555", Email = "fernanda.alves@fielddispatch.com.br" },
            new() { Nome = "Bruno Henrique Santos", Documento = "555.666.777-88", Telefone = "(11) 95555-6666", Email = null, Ativo = false }
        };

        await dbContext.Tecnicos.AddRangeAsync(tecnicos);
        await dbContext.SaveChangesAsync();

        var random = new Random(42);
        var descricoesPorTipo = new Dictionary<TipoServico, string[]>
        {
            [TipoServico.Instalacao] = ["Instalação de central de alarme com 4 sensores de presença", "Instalação de kit CFTV com 4 câmeras e DVR", "Instalação de sensor de abertura em portão principal"],
            [TipoServico.Manutencao] = ["Manutenção preventiva semestral da central de alarme", "Troca de baterias do sistema de backup", "Limpeza e ajuste de câmeras externas"],
            [TipoServico.Reparo] = ["Sensor de presença disparando falso alarme", "Central de alarme não comunica com a monitora", "Câmera do corredor sem sinal de vídeo"],
            [TipoServico.Vistoria] = ["Vistoria técnica solicitada pela seguradora", "Vistoria de funcionamento após queda de energia"],
            [TipoServico.Desativacao] = ["Desativação de sistema por encerramento de contrato", "Remoção de equipamentos a pedido do cliente"]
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
                Numero = $"OS-{DateTime.UtcNow.Year}-{contador++:D4}",
                Cliente = cliente,
                Tipo = tipo,
                Prioridade = prioridade,
                Descricao = descricao,
                CriadaEm = criadaEm
            };

            // Distribui as OSs entre os estágios do fluxo para dar variedade ao painel de despacho e ao relatório.
            var estagio = random.Next(0, 100);
            var tecnicosAtivos = tecnicos.Where(t => t.Ativo).ToList();

            if (estagio < 15)
            {
                // Permanece Aberta, sem técnico.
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
                ordem.ObservacoesFechamento = "Serviço concluído sem intercorrências. Sistema testado e funcionando.";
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
