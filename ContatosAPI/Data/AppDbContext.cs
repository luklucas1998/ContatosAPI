using Microsoft.EntityFrameworkCore;
using ContatosAPI.Models;
using System.Collections.Generic;

namespace ContatosAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }

        public DbSet<Contato> Contatos { get; set; }
    }
}
