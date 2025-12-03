using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SenaVueIntegration.Models;

namespace SenaVueIntegration.Data
{
    public class SenaVueIntegrationContext : DbContext
    {
        public SenaVueIntegrationContext (DbContextOptions<SenaVueIntegrationContext> options)
            : base(options)
        {
        }

        public DbSet<SenaVueIntegration.Models.Tarea> Tarea { get; set; } = default!;
    }
}
