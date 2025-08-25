using Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace Domain.Common
{
    public static class ExtensionesTipo
    {
        public static bool DebeSaltarValidaciónTenant(this Type t)
        {
            var booleanos = new List<bool>()
            {
                t.IsAssignableFrom(typeof(IdentityRole)),
                t.IsAssignableFrom(typeof(IdentityRoleClaim<string>)),
                t.IsAssignableFrom(typeof(IdentityUser)),
                t.IsAssignableFrom(typeof(IdentityUserLogin<string>)),
                t.IsAssignableFrom(typeof(IdentityUserRole<string>)),
                t.IsAssignableFrom(typeof(IdentityUserToken<string>)),
                t.IsAssignableFrom(typeof(IdentityUserClaim<string>)),
                t.IsAssignableFrom(typeof(ApplicationRole)),
                t.IsAssignableFrom(typeof(ApplicationUser)),
                typeof(IEntidadComun).IsAssignableFrom(t)
            };

            var resultado = booleanos.Aggregate((b1, b2) => b1 || b2);

            return resultado;
        }
    }
}
