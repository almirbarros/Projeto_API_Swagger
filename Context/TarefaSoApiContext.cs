using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SoAPI.Models;

namespace SoAPI.Context
{
    public class TarefaSoApiContext : DbContext
    {
        public TarefaSoApiContext(DbContextOptions<TarefaSoApiContext> options) : base(options)
        {

        }

        public DbSet<TarefaSoApi> Tarefas { get; set; }
    }
}