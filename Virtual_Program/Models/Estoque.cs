using Microsoft.EntityFrameworkCore;
using Virtual_Program.Models;

namespace Virtual_Program.Models
{
    public class EstoqueContext : DbContext
    {
        
        public EstoqueContext(DbContextOptions<EstoqueContext> options) : base(options)  // É o contrutor da classe
        {
        }
        public DbSet<Produto> Produtos { get; set; }



    }
}
