using Mastera.Infrastructure.InfrastructureDb;
using Mastera.Infrastructure.SAP;
using Mastera.Infrastructure.SAP.Dtos;
using Mastera.Infrastructure.SAP.Mapping;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var host = Host.CreateDefaultBuilder(args)
    .ConfigureAppConfiguration((ctx, cfg) =>
    {
        cfg.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
    })
    .ConfigureServices((ctx, services) =>
    {
        services.Configure<SapSettings>(ctx.Configuration.GetSection("API"));
        services.AddHttpClient<SapClient>();

        services.AddDbContext<MasteraDbContext>(opt =>
        {
            var conn = ctx.Configuration.GetConnectionString("DefaultConnection");
            opt.UseMySql(conn, ServerVersion.AutoDetect(conn))
               .UseSnakeCaseNamingConvention();
        });

        services.AddScoped<SapImporter>();
    })
    .Build();

using var scope = host.Services.CreateScope();
var importer = scope.ServiceProvider.GetRequiredService<SapImporter>();
await importer.RunAsync();

public class SapImporter
{
    private readonly SapClient _client;
    private readonly MasteraDbContext _db;

    public SapImporter(SapClient client, MasteraDbContext db)
    {
        _client = client;
        _db = db;
    }

    public async Task RunAsync(CancellationToken cancellationToken = default)
    {
        const int pageSize = 50;
        var skip = 0;

        while (true)
        {
            var page = await _client.GetPageAsync(skip, pageSize, cancellationToken);
            var results = page.Data?.Data.Results ?? new List<ZbpHeaderDto>();

            if (results.Count == 0)
                break;

            var maxCursor = await _db.BusinessPartners
                .MaxAsync(b => (int?)b.CursorId, cancellationToken) ?? 0;

            var currentCursorId = maxCursor + 1;

            foreach (var dto in results)
            {
                var entity = dto.ToEntity();
                entity.CursorId = currentCursorId++;

                var existing = await _db.BusinessPartners
                    .Include(b => b.Identifications)
                    .FirstOrDefaultAsync(b =>
                        b.PartnerNumber == entity.PartnerNumber,
                        cancellationToken);

                if (existing == null)
                {
                    _db.BusinessPartners.Add(entity);
                }
                else
                {
                    existing.Name1 = entity.Name1; 
                    existing.Name2 = entity.Name2; 
                    existing.Name3 = entity.Name3; 
                    existing.BlockReason = entity.BlockReason; 
                    existing.BusinessGroup = entity.BusinessGroup;
                    existing.Indicator = entity.Indicator; 
                    existing.Street = entity.Street; 
                    existing.Phone1 = entity.Phone1; 
                    existing.Phone2 = entity.Phone2; 
                    existing.Fax = entity.Fax; 
                    existing.SearchTerm1 = entity.SearchTerm1; 
                    existing.SearchTerm2 = entity.SearchTerm2; 
                    existing.TaxStatus = entity.TaxStatus; 
                    existing.Status = entity.Status;
                    existing.Class = entity.Class;

                    // update cursor
                    existing.CursorId = entity.CursorId;

                    _db.BusinessPartnerIdentifications
                        .RemoveRange(existing.Identifications);

                    _db.BusinessPartnerCompanies
                        .RemoveRange(existing.Companies);

                    _db.BusinessPartnerIndustries
                        .RemoveRange(existing.Industries);

                    existing.Identifications = entity.Identifications;
                    existing.Companies = entity.Companies;
                    existing.Industries = entity.Industries;
                }
            }

            await _db.SaveChangesAsync(cancellationToken);

            if (!page.HasMore)
                break;

            skip += pageSize;
        }

    }
}
