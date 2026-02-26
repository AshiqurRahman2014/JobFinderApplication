
using JobFinder.Entities.Admininstation.Models;
using JobFinder.Entities.Todos.Models;
using Microsoft.EntityFrameworkCore;

namespace JobFinder.Data.Db
{
    public class JobFinderDbContext : DbContext
    {
        #region Constructor
        public JobFinderDbContext(DbContextOptions<JobFinderDbContext> options) : base(options) { }
        #endregion

        #region Configurations
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            new DataBuilder(modelBuilder).Build();
        }

        #endregion

        #region DbSets
        public DbSet<DbTodoItem> TodoItems { get; set; } = null!;
        public DbSet<DbRole> Roles { get; set; } = null!;
        public DbSet<DbUser> Users { get; set; } = null!;
        #endregion 
    }
}
