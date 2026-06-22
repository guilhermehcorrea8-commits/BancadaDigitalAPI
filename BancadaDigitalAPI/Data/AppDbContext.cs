using BancadaDigitalAPI.Models;
using Microsoft.EntityFrameworkCore;
namespace BancadaDigitalAPI.Data;
// A ponte de comunicação entre o código C# e o SQL Server
public class AppDbContext : DbContext
{
public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
// Representa a tabela "Historico" na base de dados
public DbSet<RegistroBancada> Historico { get; set; }
}