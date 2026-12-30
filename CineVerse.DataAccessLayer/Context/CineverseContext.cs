using CineVerse.EntityLayer.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CineVerse.DataAccessLayer.Context
{
    public class CineverseContext : IdentityDbContext<AppUser,IdentityRole<int>,
        int>
    {
        public CineverseContext(DbContextOptions<CineverseContext> options) : base(options)
        {
        }
        public DbSet<Actor> Actors { get; set; }
        public DbSet<Genre> Genres { get; set; }
        public DbSet<Movie> Movies { get; set; }
        public DbSet<MovieActor> MovieActors { get; set; }
        public DbSet<Review> Reviews { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Genre>(entity =>
            {
                entity.Property(x => x.GenreTitle).HasMaxLength(80);
                entity.Property(x => x.GenreIcon).HasMaxLength(60);
                entity.HasIndex(x => x.GenreTitle).IsUnique();
            });
            modelBuilder.Entity<Movie>(entity =>
            {
                entity.Property(x => x.MovieTitle).HasMaxLength(200);
                entity.Property(x => x.MovieSlug).HasMaxLength(200);
                entity.Property(x => x.MovieImdbRating).HasPrecision(3, 1);
                entity.HasIndex(x => x.MovieSlug).IsUnique();
            });
            modelBuilder.Entity<MovieGenre>(entity =>
            {
                entity.HasIndex(x => new { x.MovieId, x.GenreId }).IsUnique();
                entity.HasOne(x => x.Genre).WithMany(x => x.MovieGenres).HasForeignKey(x => x.GenreId).OnDelete(DeleteBehavior.Restrict);
            });
            modelBuilder.Entity<Actor>(entity =>
            {
                entity.Property(x => x.ActorName).HasMaxLength(50);
                entity.Property(x => x.ActorSurname).HasMaxLength(50);
            });
            modelBuilder.Entity<MovieActor>().HasIndex(x => new { x.MovieId, x.ActorId }).IsUnique();
            modelBuilder.Entity<Review>(entity =>
            {
                entity.Property(x => x.ReviewTitle).HasMaxLength(100);
                entity.Property(x => x.ReviewComment).HasMaxLength(2000);
                entity.HasIndex(x => new { x.MovieId, x.AppUserId }).IsUnique();
            });

            modelBuilder.Entity<AppUser>(entity =>
            {
                entity.Property(x => x.Name).HasMaxLength(50);
                entity.Property(x => x.Surname).HasMaxLength(50);
            });

        }
        public DbSet<MovieGenre> MovieGenres { get; set; }

    }
}
