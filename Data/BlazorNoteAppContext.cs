using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using BlazorNoteApp.Models;

namespace BlazorNoteApp.Data
{
    public class BlazorNoteAppContext : DbContext
    {
        public BlazorNoteAppContext (DbContextOptions<BlazorNoteAppContext> options)
            : base(options)
        {
        }

        public DbSet<BlazorNoteApp.Models.Notes> Notes { get; set; } = default!;
    }
}
