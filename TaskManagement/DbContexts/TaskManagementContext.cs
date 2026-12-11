using Microsoft.EntityFrameworkCore;
using TaskManagement.Models;
// "Task" is also a class in System.Threading.Tasks, so an alias is used to avoid the conflict
using TaskModel = TaskManagement.Models.Task;

namespace TaskManagement.DbContexts
{
    public class TaskManagementContext : DbContext
    {
        public TaskManagementContext(DbContextOptions<TaskManagementContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Username and Email must be unique for each user
            modelBuilder.Entity<User>().HasIndex(x => x.Username).IsUnique();
            modelBuilder.Entity<User>().HasIndex(x => x.Email).IsUnique();

            // A status that is used by tasks can not be deleted
            modelBuilder.Entity<TaskModel>()
                .HasOne(x => x.Status).WithMany()
                .HasForeignKey(x => x.StatusId)
                .OnDelete(DeleteBehavior.Restrict);

            // Seeding
            modelBuilder.Entity<Lookup>().HasData(
                // Major Code = 1 => Task Statuses
                new Lookup { Id = 1, MajorCode = 1, MinorCode = 0, Name = "Task Statuses" },
                new Lookup { Id = 2, MajorCode = 1, MinorCode = 1, Name = "Initiated" },
                new Lookup { Id = 3, MajorCode = 1, MinorCode = 2, Name = "In Progress" },
                new Lookup { Id = 4, MajorCode = 1, MinorCode = 3, Name = "Completed" },
                new Lookup { Id = 5, MajorCode = 1, MinorCode = 4, Name = "Cancelled" }
            );
        }

        // Tables <--> DbSet
        public DbSet<User> Users { get; set; }
        public DbSet<Lookup> Lookups { get; set; }
        public DbSet<TaskModel> Tasks { get; set; }
    }
}
