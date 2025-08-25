using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection;
using System.Security.Claims;
using Application.Interfaces;
using Domain.Common;
using Domain.Entities;
using Persistence.Configuration;
using System.Linq.Expressions;

namespace Persistence.Context
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        private readonly IDateTimeService _dateTimeService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private string tenantId;
        public ApplicationDbContext(DbContextOptions options,
            IDateTimeService dateTimeService, IHttpContextAccessor httpContextAccessor) : base(options)
        {
            _dateTimeService = dateTimeService;
            _httpContextAccessor = httpContextAccessor;
            tenantId = _httpContextAccessor.HttpContext?.User?.FindFirstValue("id");
        }

        public DbSet<TablaMaestra> TablaMaestra { get; set; }
        public DbSet<Menu> Menus { get; set; }
        public DbSet<RolMenu> RolesMenus { get; set; }
        public DbSet<Cliente> Clientes { get; set; }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = new CancellationToken())
        {
            var userName = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
           
            foreach (var entry in ChangeTracker.Entries())
            {
                if (entry.Entity is AuditableBaseEntity auditableEntity)
                {
                    switch (entry.State)
                    {
                        case EntityState.Added:
                            auditableEntity.Estado = "A";
                            auditableEntity.FechaCreacion = _dateTimeService.NowPeru;
                            auditableEntity.CreadoPor = userName;
                            break;

                        case EntityState.Modified:
                            auditableEntity.FechaEdicion = _dateTimeService.NowPeru;
                            auditableEntity.EditadoPor = userName;
                            break;
                    }
                }

                if (entry.State == EntityState.Added && entry.Entity is IEntidadTenant entidadTenant)
                {
                    if (string.IsNullOrEmpty(tenantId))
                    {
                        throw new Exception("TenantId no encontrado al momento de crear el registro.");
                    }

                    entidadTenant.TenantId = tenantId;
                }
            }

            return base.SaveChangesAsync(cancellationToken);
        }

        ////permite a EF Core encontrar todas las clases de configuración en el ensamblado actual y aplicarlas
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Aplicar todas las configuraciones desde el ensamblado
            //modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
            modelBuilder.ApplyConfiguration(new TablaMaestraConfig());
            base.OnModelCreating(modelBuilder);

            foreach (var entidad in modelBuilder.Model.GetEntityTypes())
            {
                var tipo = entidad.ClrType;
                if (typeof(IEntidadTenant).IsAssignableFrom(tipo))
                {
                    var metodo = typeof(ApplicationDbContext).GetMethod(nameof(ArmarFiltroGlobalTenant), 
                        BindingFlags.NonPublic | BindingFlags.Static)?.MakeGenericMethod(tipo);
                
                    var filtro = metodo?.Invoke(null, new object[] { this })!;
                    entidad.SetQueryFilter((LambdaExpression)filtro);
                    entidad.AddIndex(entidad.FindProperty(nameof(IEntidadTenant.TenantId))!);
                }
                else if (tipo.DebeSaltarValidaciónTenant())
                {
                    continue;
                }
                else
                {
                    throw new Exception($"La entidad {entidad} no ha sido marcada como Tenant o común.");
                }

            }
        }

        private static LambdaExpression ArmarFiltroGlobalTenant<TEntidad>(ApplicationDbContext context) where TEntidad: class, IEntidadTenant
        {
            Expression<Func<TEntidad, bool>> filtro = x => x.TenantId.Equals(context.tenantId);
            return filtro;
        }
    }
}
