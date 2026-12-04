using System.Data.Entity.Migrations;
using System.Linq;
using Sistema_Gestion_Biblioteca_Escolar.Models;

namespace Sistema_Gestion_Biblioteca_Escolar.Migrations
{
    internal sealed class Configuration
        : DbMigrationsConfiguration<BibliotecaContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = false;
        }

        protected override void Seed(BibliotecaContext context)
        {
            // Precarga de una cuenta de demostración.
            if (!context.Cuentas.Any(c => c.NombreUsuario == "Admin"))
            {
                context.Cuentas.Add(new CuentaPersonal
                {
                    NombreUsuario = "Admin",
                    ContrasenaHash = "zAxuitfZAiwu5qhCB2u/54237YJDIqrIyMJ88RBZGVB4UYPBy5xUvIILqI351JR/"
                });

                context.SaveChanges();
            }
        }
    }
}