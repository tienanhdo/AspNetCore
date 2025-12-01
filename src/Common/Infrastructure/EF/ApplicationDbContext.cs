using Core.Extensions;
using Core.Models.Base;
using Infrastructure.AggregatesModel.Master.Identity;
using Infrastructure.AggregatesModel.Master.SystemAdministration;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace Infrastructure.EF
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, Guid, ApplicationUserClaim,
        ApplicationUserRole, ApplicationUserLogin, ApplicationRoleClaim, ApplicationUserToken>
    {
        public ApplicationDbContext()
        {

        }
        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            if (!options.IsConfigured)
            {
                IConfigurationRoot configuration = new ConfigurationBuilder()
                   .SetBasePath(Directory.GetCurrentDirectory())
                   .AddJsonFile($"appsettings.json")
                   .Build();
                var connectionString = configuration.GetConnectionString("DefaultConnection");
                options.UseSqlServer(connectionString);
            }
        }
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }
        public DbSet<Position> Positions { get; set; }
        public DbSet<Module> Modules { get; set; }
        public DbSet<Page> Pages { get; set; }
        public DbSet<Permission> Permissions { get; set; }
        public DbSet<Menu> Menus { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var id = TokenExtensions.GetUserId();
            Guid userId = string.IsNullOrEmpty(id) ? Guid.Empty : Guid.Parse(id);
            var dateTime = DateTime.Now;

            foreach (var entry in ChangeTracker.Entries().Where(e => e.Entity is IAuditableEntity))
            {
                var auditable = (IAuditableEntity)entry.Entity;

                switch (entry.State)
                {
                    case EntityState.Added:
                        auditable.CreatedBy = userId;
                        auditable.CreatedDate = dateTime;
                        break;
                    case EntityState.Modified:
                        auditable.UpdatedBy = userId;
                        auditable.UpdatedDate = dateTime;
                        entry.Property(nameof(IAuditableEntity.UpdatedBy)).IsModified = true;
                        entry.Property(nameof(IAuditableEntity.UpdatedDate)).IsModified = true;
                        break;
                }
            }
            return await base.SaveChangesAsync(cancellationToken);
        }

    }
}
