using Microsoft.EntityFrameworkCore;
using MinimalApi.Dominio.Entidades;

namespace MinimalApi.Infraestrutura.Db;

public class DbContexto : DbContext
{
    private readonly IConfiguration _configuration;
    public DbSet<Administrador>? Administradores { get; set; }

    public DbContexto(IConfiguration configuration)
    {
        _configuration = configuration;
    }
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            var strConexao = _configuration.GetConnectionString("MySQL");
            if (!string.IsNullOrEmpty(strConexao))
            {
                optionsBuilder.UseMySql(strConexao, ServerVersion.AutoDetect(strConexao));
            }
        }
    }
}