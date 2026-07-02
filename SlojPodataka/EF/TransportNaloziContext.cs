using Microsoft.EntityFrameworkCore;
using SlojPodataka.Klase;

namespace SlojPodataka.EF
{
    // EF Core DbContext za bazu TransportNalozi
    public class TransportNaloziContext : DbContext
    {
        public TransportNaloziContext(DbContextOptions<TransportNaloziContext> options)
            : base(options)
        {

        }

        public DbSet<Korisnik> Korisnici => Set<Korisnik>();
        public DbSet<Vozac> Vozaci => Set<Vozac>();
        public DbSet<Kamion> Kamioni => Set<Kamion>();
        public DbSet<TransportniNalog> TransportniNalozi => Set<TransportniNalog>();
        public DbSet<TackaRute> TackeRute => Set<TackaRute>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Korisnik>(e =>
            {
                e.ToTable("Korisnik");
                e.HasKey(k => k.KorisnikID);
                e.HasDiscriminator<string>(k => k.TipKorisnika)
                    .HasValue<Administrator>("Admin")
                    .HasValue<Dispecer>("Dispečer")
                    .HasValue<Klijent>("Klijent");
            });

            modelBuilder.Entity<Vozac>(e =>
            {
                e.ToTable("Vozac");
                e.HasKey(v => v.VozacID);
            });

            modelBuilder.Entity<Kamion>(e =>
            {
                e.ToTable("Kamion");
                e.HasKey(k => k.Registracija);
            });

            modelBuilder.Entity<TransportniNalog>(e =>
            {
                e.ToTable("TransportniNalog");
                e.HasKey(n => n.NalogID);
                e.Property(n => n.DatumKreiranja).HasDefaultValueSql("GETDATE()");
                e.Property(n => n.Status).HasDefaultValue("Kreiran");

                e.HasOne(n => n.Klijent)
                    .WithMany()
                    .HasForeignKey(n => n.KlijentID)
                    .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(n => n.Vozac)
                    .WithMany()
                    .HasForeignKey(n => n.VozacID)
                    .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(n => n.Kamion)
                    .WithMany()
                    .HasForeignKey(n => n.Registracija)
                    .OnDelete(DeleteBehavior.Restrict);

                // Master-detail (celina-deo): nalog (celina) <-> tacke rute (delovi)
                e.HasMany(n => n.TackeRute)
                    .WithOne(t => t.Nalog)
                    .HasForeignKey(t => t.NalogID)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<TackaRute>(e =>
            {
                e.ToTable("TackaRute");
                e.HasKey(t => t.TackaID);
            });
        }
    }
}
