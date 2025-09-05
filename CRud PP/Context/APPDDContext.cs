using CRud_PP.Modules;
using Microsoft.EntityFrameworkCore;

namespace CRud_PP.Context
{
    public class APPDDContext : DbContext
    {
        public APPDDContext(DbContextOptions<APPDDContext> options) : base(options)
        {

        }
        public DbSet<Person> Persons { get; set; }
    }
}
