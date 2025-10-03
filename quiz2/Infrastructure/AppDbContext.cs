using Microsoft.EntityFrameworkCore;
using quiz2.Entities;

namespace quiz2.Infrastructure
{
    public class AppDbContext : DbContext
    {
        public DbSet<Card> Cards { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                @"Server=DESKTOP-Q3HHNR8\SQLEXPRESS;Database=Bank;Integrated Security=true;TrustServerCertificate=True;");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Card>().HasKey(c => c.CardNumber);
            modelBuilder.Entity<Transaction>().HasKey(t => t.TransactionId);

            modelBuilder.Entity<Transaction>()
            .HasOne(t => t.SourceCard)
            .WithMany(c => c.SourceTransactions)
            .HasForeignKey(t => t.SourceCardNumber)
            .OnDelete(DeleteBehavior.Restrict); 

            modelBuilder.Entity<Transaction>()
            .HasOne(t => t.DestinationCard)
            .WithMany(c => c.DestinationTransactions)
            .HasForeignKey(t => t.DestinationCardNumber)
            .OnDelete(DeleteBehavior.Restrict);


            modelBuilder.Entity<Card>().HasData(
                new Card { CardNumber = "6037991760379917", Balance = 160, HolderName = "Shadi", Password = "1234", IsActive = true },
                new Card { CardNumber = "6037991660379916", Balance = 150, HolderName = "Zahra", Password = "1234", IsActive = true },
                new Card { CardNumber = "6037991860379918", Balance = 50, HolderName = "Sara", Password = "1234", IsActive = true },
                new Card { CardNumber = "6037991960379919", Balance = 2000, HolderName = "Yasaman", Password = "1234", IsActive = true }
                );
        }
        
    }
}
