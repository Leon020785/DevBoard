using Microsoft.EntityFrameworkCore;
using DevBoard.Domain.Entities;

namespace DevBoard.Infrastructure.Persistence
{
    public class DevBoardDbContext : DbContext
    {
        public DevBoardDbContext(DbContextOptions<DevBoardDbContext> options) : base(options) 
        {
            
        }
        //DbSet properties:
        public DbSet<User> Users { get; set; }  
        public DbSet<Project> Projects { get; set; }
        public DbSet <ProjectTask> Tasks { get; set; }
        public DbSet <ProjectMember> ProjectMembers { get; set; }  
        public DbSet <Comment> Comments { get; set; }
        public DbSet<Tag> Tags { get; set; }
        public DbSet<TaskTag> TaskTags { get; set; }




        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ProjectMember>()
                .HasKey(pm => new { pm.ProjectId, pm.UserId });

            modelBuilder.Entity<TaskTag>()
                .HasKey(tt => new {tt.TaskId, tt.TagId});
        }

    }


}
