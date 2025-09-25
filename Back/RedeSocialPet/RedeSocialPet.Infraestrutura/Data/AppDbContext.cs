using Microsoft.EntityFrameworkCore;
using RedeSocialPet.Domain.Entities;

namespace RedeSocialPet.Infraestrutura.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; } = null!;
        public DbSet<Pet> Pets { get; set; } = null!;
        public DbSet<Post> Posts { get; set; } = null!;
        public DbSet<Analysis> Analyses { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuração do relacionamento entre User e Pets
            modelBuilder.Entity<Pet>()
                .HasOne(p => p.User)
                .WithMany(u => u.Pets)
                .HasForeignKey(p => p.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Configuração do relacionamento entre Post e Analysis
            modelBuilder.Entity<Post>()
                .HasOne(p => p.Analysis)
                .WithOne()
                .HasForeignKey<Analysis>(a => a.PostId)
                .OnDelete(DeleteBehavior.Cascade);

            // Configuração do relacionamento entre Pet e Posts (se aplicável)
            modelBuilder.Entity<Post>()
                .HasOne(p => p.Pet)
                .WithMany(pet => pet.Posts)
                .HasForeignKey(p => p.PetId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}