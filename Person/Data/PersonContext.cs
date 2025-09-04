using Microsoft.EntityFrameworkCore;
using Person.models;

namespace Person.Data;

public class PersonContext: DbContext
{
   public DbSet<PersonModel> Person { get; set; }

   protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
   {
      optionsBuilder.UseSqlite("Data Source=Person.sqlite");
      
      base.OnConfiguring(optionsBuilder);
   }
}