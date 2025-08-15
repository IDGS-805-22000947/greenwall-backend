using GreenWall.Api.Entidades;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GreenWall.Api.Data
{
    public static class SeedData
    {
        public static async Task Initialize(IServiceProvider serviceProvider)
        {
            var context = serviceProvider.GetRequiredService<ApplicationDbContext>();
            var userManager = serviceProvider.GetRequiredService<UserManager<Usuario>>();
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            // --- 1. Creación de Roles ---
            string adminRoleName = "Administrador";
            string clientRoleName = "Cliente";

            if (!await roleManager.RoleExistsAsync(adminRoleName))
            {
                await roleManager.CreateAsync(new IdentityRole(adminRoleName));
            }
            if (!await roleManager.RoleExistsAsync(clientRoleName))
            {
                await roleManager.CreateAsync(new IdentityRole(clientRoleName));
            }

            // --- 2. Creación de Usuario Administrador ---
            string adminEmail = "admin@greenwall.com";
            if (await userManager.FindByEmailAsync(adminEmail) == null)
            {
                var adminUser = new Usuario
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    NombreCompleto = "Administrador del Sistema",
                    EmailConfirmed = true
                };
                var result = await userManager.CreateAsync(adminUser, "Admin123*");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, adminRoleName);
                }
            }

            // --- 3. Sembrado de Datos si la base de datos está vacía ---
            if (!context.Materiales.Any())
            {
                // --- 3a. Crear el catálogo maestro de materiales (ahora SIN precio) ---
                var materiales = new List<Material>
                {
                    new Material { Nombre = "Mini Bomba Sumergible 3V-6V", Unidad = "pz" },
                    new Material { Nombre = "Ventilador Raspberry 5v", Unidad = "pz" },
                    new Material { Nombre = "Fuente Conmutada 5v 10a", Unidad = "pz" },
                    new Material { Nombre = "Modulo Relevador 4 Canales 5v", Unidad = "pz" },
                    new Material { Nombre = "ESP 32", Unidad = "pz" },
                    new Material { Nombre = "Sensor De Humedad De Tierra", Unidad = "pz" },
                    new Material { Nombre = "Sensor Calidad Aire ENS160+AHT21", Unidad = "pz" },
                    new Material { Nombre = "Manguera", Unidad = "m" },
                    new Material { Nombre = "Aspersor por goteo", Unidad = "pz" },
                    new Material { Nombre = "Cables dupont", Unidad = "pz" },
                    new Material { Nombre = "Maceta para muro verde", Unidad = "pz" },
                    new Material { Nombre = "Tierra preparada", Unidad = "kg" },
                    new Material { Nombre = "Planta Chlorophytum comosum", Unidad = "pz" },
                    new Material { Nombre = "Almacén de agua 10L", Unidad = "pz" }
                };
                await context.Materiales.AddRangeAsync(materiales);
                await context.SaveChangesAsync(); // Guardamos para que los materiales obtengan un ID

                // --- 3b. Crear el primer movimiento de inventario (Entrada inicial) para cada material ---
                var movimientosIniciales = new List<MovimientoInventario>
                {
                    new MovimientoInventario { MaterialId = materiales[0].Id, Fecha = DateTime.Now, Tipo = "Entrada", CantidadEntrada = 100, CostoUnitarioEntrada = 50, Debe = 5000, SaldoCantidad = 100, SaldoValor = 5000, CostoPromedioPonderado = 50 },
                    new MovimientoInventario { MaterialId = materiales[1].Id, Fecha = DateTime.Now, Tipo = "Entrada", CantidadEntrada = 50, CostoUnitarioEntrada = 60, Debe = 3000, SaldoCantidad = 50, SaldoValor = 3000, CostoPromedioPonderado = 60 },
                    new MovimientoInventario { MaterialId = materiales[2].Id, Fecha = DateTime.Now, Tipo = "Entrada", CantidadEntrada = 50, CostoUnitarioEntrada = 125, Debe = 6250, SaldoCantidad = 50, SaldoValor = 6250, CostoPromedioPonderado = 125 },
                    // ... Y así sucesivamente para todos los materiales, estableciendo su stock y costo inicial
                };
                await context.MovimientosInventario.AddRangeAsync(movimientosIniciales);
                await context.SaveChangesAsync();

                // --- 3c. Crear un Producto ---
                var productoMuroVerde = new Producto
                {
                    Nombre = "Muro Verde Inteligente Básico",
                    Descripcion = "Muro verde automatizado con sensores de humedad y calidad de aire."
                };
                await context.Productos.AddAsync(productoMuroVerde);
                await context.SaveChangesAsync();

                // --- 3d. Vincular Materiales al Producto (la "receta" por m²) ---
                var receta = new List<ProductoMaterial>
                {
                    new ProductoMaterial { ProductoId = productoMuroVerde.Id, MaterialId = materiales[0].Id, CantidadPorM2 = 4 },
                    new ProductoMaterial { ProductoId = productoMuroVerde.Id, MaterialId = materiales[1].Id, CantidadPorM2 = 1 },
                    new ProductoMaterial { ProductoId = productoMuroVerde.Id, MaterialId = materiales[2].Id, CantidadPorM2 = 1 },
                    new ProductoMaterial { ProductoId = productoMuroVerde.Id, MaterialId = materiales[3].Id, CantidadPorM2 = 1 },
                    new ProductoMaterial { ProductoId = productoMuroVerde.Id, MaterialId = materiales[4].Id, CantidadPorM2 = 1 },
                    new ProductoMaterial { ProductoId = productoMuroVerde.Id, MaterialId = materiales[5].Id, CantidadPorM2 = 4 },
                    new ProductoMaterial { ProductoId = productoMuroVerde.Id, MaterialId = materiales[6].Id, CantidadPorM2 = 1 },
                    new ProductoMaterial { ProductoId = productoMuroVerde.Id, MaterialId = materiales[7].Id, CantidadPorM2 = 5 },
                    new ProductoMaterial { ProductoId = productoMuroVerde.Id, MaterialId = materiales[8].Id, CantidadPorM2 = 4 },
                    new ProductoMaterial { ProductoId = productoMuroVerde.Id, MaterialId = materiales[9].Id, CantidadPorM2 = 40 },
                    new ProductoMaterial { ProductoId = productoMuroVerde.Id, MaterialId = materiales[10].Id, CantidadPorM2 = 4 },
                    new ProductoMaterial { ProductoId = productoMuroVerde.Id, MaterialId = materiales[11].Id, CantidadPorM2 = 4 },
                    new ProductoMaterial { ProductoId = productoMuroVerde.Id, MaterialId = materiales[12].Id, CantidadPorM2 = 4 },
                    new ProductoMaterial { ProductoId = productoMuroVerde.Id, MaterialId = materiales[13].Id, CantidadPorM2 = 1 }
                };
                await context.ProductoMateriales.AddRangeAsync(receta);
                await context.SaveChangesAsync();
            }
        }
    }
}