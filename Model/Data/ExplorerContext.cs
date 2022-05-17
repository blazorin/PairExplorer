using Microsoft.EntityFrameworkCore;


namespace Model.Data;

public class ExplorerContext : DbContext
{
    public DbSet<Pair> Pairs { get; set; }
    
    protected override void OnConfiguring(DbContextOptionsBuilder builder)
    {
       builder.UseSqlite("Filename=Explorer.db");

       base.OnConfiguring(builder);
    }

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<Pair>().HasKey(p => p.PairAddr);
        model.Entity<Pair>().HasIndex(p => p.RouterFactoryAddr).IsUnique(false);
        
        // Demo Pair
        model.Entity<Pair>().HasData(new Pair
        {
            PairAddr = "0x00demoPair", Token0Addr = "0x00demoToken0", Token1Addr = "0x00demoToken1",
            Token0Reserves = "1000", Token1Reserves = "2000", RouterFactoryAddr = "0x00demoFactory"
        });
    }
}