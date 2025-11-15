using CloudBlog.Core.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CloudBlog.Infrastructure
{
    public class CloudBlogDbContext : DbContext
    {
        public CloudBlogDbContext(DbContextOptions<CloudBlogDbContext> options) : base(options) { }

        public DbSet<Post> Posts { get; set; } = null!;
        public DbSet<Comment> Comments { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Post>() // posts
                .HasMany(p => p.Comments) // can have many comments
                .WithOne(c => c.Post) // setup comment fk
                .HasForeignKey(c => c.PostId)
                .OnDelete(DeleteBehavior.Cascade); // set cascade delete

            base.OnModelCreating(modelBuilder);
        }
    }
}
