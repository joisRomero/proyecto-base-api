using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Persistence.Context;

namespace Persistence.Seeds
{
    public static class TablaMaestraSeed
    {
        public static async Task SeedAsync(ApplicationDbContext context)
        {
            List<int> listaCodigoTabla = await context.TablaMaestra.Select(a => a.CodigoTabla).Distinct().ToListAsync();

            if(!listaCodigoTabla.Contains(1))
            {
                var listaTablaMaestra1 = new List<TablaMaestra>()
                {
                    new() { Id = 1000, CodigoTabla = 1, CodigoFila = 0, DecripcionCorta = "TIPO VENTA", DescripcionLarga = "Tipos de venta", Estado = "A"},
                    new() { Id = 1001, CodigoTabla = 1, CodigoFila = 1, DecripcionCorta = "Por perfil", DescripcionLarga = "Venta por perfil", Estado = "A"},
                    new() { Id = 1002, CodigoTabla = 1, CodigoFila = 2, DecripcionCorta = "Cuenta completa", DescripcionLarga = "Venta de cuenta completa", Estado = "A"},

                    new() { Id = 2000, CodigoTabla = 2, CodigoFila = 0, DecripcionCorta = "TIPO CUENTA", DescripcionLarga = "Tipos de cuenta", Estado = "A"},
                    new() { Id = 2001, CodigoTabla = 2, CodigoFila = 1, DecripcionCorta = "Manual", DescripcionLarga = "Manual", Estado = "A"},
                    new() { Id = 2002, CodigoTabla = 2, CodigoFila = 2, DecripcionCorta = "Registrado", DescripcionLarga = "Registrado", Estado = "A"},
                };

                await context.TablaMaestra.AddRangeAsync(listaTablaMaestra1);
                _ = await context.SaveChangesAsync();
            }

            if (!listaCodigoTabla.Contains(2))
            {
                var listaTablaMaestra2 = new List<TablaMaestra>()
                {
                    new() { Id = 2000, CodigoTabla = 2, CodigoFila = 0, DecripcionCorta = "TIPO CUENTA", DescripcionLarga = "Tipos de cuenta", Estado = "A"},
                    new() { Id = 2001, CodigoTabla = 2, CodigoFila = 1, DecripcionCorta = "Manual", DescripcionLarga = "Manual", Estado = "A"},
                    new() { Id = 2002, CodigoTabla = 2, CodigoFila = 2, DecripcionCorta = "Registrado", DescripcionLarga = "Registrado", Estado = "A"},
                };

                await context.TablaMaestra.AddRangeAsync(listaTablaMaestra2);
                _ = await context.SaveChangesAsync();
            }
        }
    }
}
