using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CleanArchMvc.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CleanArchMvc.Infra.Data.Context
{
    //* DbContext é a classe principal do Entity Framework, ela permite conectar no banco de dados, consultar dados, inserir, atualizar, remover registros e mapear entidades para tabelas
    public class ApplicationDbContext : DbContext
    {
        //* Esse options carrega configurações como: qual banco usar, connectionString, provider (por exemplo SQL Server) e opções do EF Core
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
        }
    }
}
