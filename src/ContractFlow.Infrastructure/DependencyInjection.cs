using ContractFlow.Core.Interfaces;
using ContractFlow.Infrastructure.Data;
using ContractFlow.Infrastructure.Repositories;
using ContractFlow.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ContractFlow.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<BlobStorageOptions>(configuration.GetSection(BlobStorageOptions.Section));
        services.Configure<OpenAIOptions>(configuration.GetSection(OpenAIOptions.Section));

        var conn = configuration.GetConnectionString("DefaultConnection");
        if (string.IsNullOrEmpty(conn) || conn.Contains(".db", StringComparison.OrdinalIgnoreCase))
        {
            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlite(conn ?? "Data Source=ContractFlow.db"));
        }
        else
        {
            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(conn,
                    b => b.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName)));
        }

        services.AddHttpClient<IContractAnalysisService, OpenAIContractAnalysisService>();

        services.AddScoped<IDocumentRepository, DocumentRepository>();
        services.AddScoped<IAuditLogRepository, AuditLogRepository>();
        services.AddSingleton<IBlobStorageService, BlobStorageService>();
        services.AddSingleton<ITextExtractionService, TextExtractionService>();

        return services;
    }
}
