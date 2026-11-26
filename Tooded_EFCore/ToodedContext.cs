namespace Tooded_EFCore;

using Microsoft.EntityFrameworkCore;
public class ToodedContext : DbContext
{
    public DbSet<Toode> Toodetabel => Set<Toode>();
    public DbSet<Kategooria> Kategooriatabel => Set<Kategooria>();
    public DbSet<Kasutaja> Kasutajad => Set<Kasutaja>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer(
            @"Server=(localdb)\MSSQLLocalDB;Database=Tooded_DB;Trusted_Connection=True;TrustServerCertificate=True;");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Kategooria>().ToTable("Kategooriatabel");
        modelBuilder.Entity<Toode>().ToTable("Toodetabel");

        // Algandmed: ilma kategooriateta ei saa toodet lisada
        modelBuilder.Entity<Kategooria>().HasData(
            new Kategooria { Id = 1, Kategooria_nimetus = "Joogid" },
            new Kategooria { Id = 2, Kategooria_nimetus = "Puu- ja köögiviljad" },
            new Kategooria { Id = 3, Kategooria_nimetus = "Maiustused" });
        modelBuilder.Entity<Toode>().HasData(RimiLisatooted.UuedTooted());
        modelBuilder.Entity<Toode>().HasData(   
    new Toode
    {
        Id = -801004,
        Toodenimetus = "Mahl õuna Rimi 1l",
        Hind = 1.29m,
        Kogus = 20,
        KategooriaId = 1,
        Pilt = "rimi-801004.jpg"
    },
    new Toode
    {
        Id = -924304,
        Toodenimetus = "Apelsinimahl Selection by Rimi 0,5l",
        Hind = 3.39m,
        Kogus = 20,
        KategooriaId = 1,
        Pilt = "rimi-924304.jpg"
    },
    new Toode
    {
        Id = -1356194,
        Toodenimetus = "Porgandi-peedimahl Kadarbiku 0,33l",
        Hind = 2.39m,
        Kogus = 20,
        KategooriaId = 1,
        Pilt = "rimi-1356194.jpg"
    },
    new Toode
    {
        Id = -815307,
        Toodenimetus = "Kurk RIMI 300g",
        Hind = 1.09m,
        Kogus = 20,
        KategooriaId = 2,
        Pilt = "rimi-815307.jpg"
    },
    new Toode
    {
        Id = -978280,
        Toodenimetus = "Brokoli RIMI 350g",
        Hind = 1.79m,
        Kogus = 20,
        KategooriaId = 2,
        Pilt = "rimi-978280.jpg"
    },
    new Toode
    {
        Id = -296781,
        Toodenimetus = "Ploomtomat punane mini 1kl, 250g",
        Hind = 2.29m,
        Kogus = 20,
        KategooriaId = 2,
        Pilt = "rimi-296781.jpg"
    },
    new Toode
    {
        Id = -171334,
        Toodenimetus = "Tume šokolaad 70% Kalev Bitter 100g",
        Hind = 2.45m,
        Kogus = 20,
        KategooriaId = 3,
        Pilt = "rimi-171334.jpg"
    },
    new Toode
    {
        Id = -802411,
        Toodenimetus = "Valge šokolaad Poesia 100g",
        Hind = 1.49m,
        Kogus = 20,
        KategooriaId = 3,
        Pilt = "rimi-802411.jpg"
    },
    new Toode
    {
        Id = -802409,
        Toodenimetus = "Tume šokolaad Poesia 100g",
        Hind = 1.49m,
        Kogus = 20,
        KategooriaId = 3,
        Pilt = "rimi-802409.jpg"
    });
    }
}
