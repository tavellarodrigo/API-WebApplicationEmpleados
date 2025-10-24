using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using WebApplicationEmpleados.Models;

namespace WebApplicationEmpleados.Data
{
    public class WebApplicationEmpleadosContext : DbContext
    {
        public WebApplicationEmpleadosContext (DbContextOptions<WebApplicationEmpleadosContext> options)
            : base(options)
        {
        }

        public DbSet<WebApplicationEmpleados.Models.Empleado> Empleado { get; set; } = default!;
    }
}
