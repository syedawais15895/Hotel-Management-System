using Microsoft.EntityFrameworkCore;

namespace HotelManagement.Guest
{
    public class GuestsDbcontext : DbContext
    {
        public GuestsDbcontext(DbContextOptions<GuestsDbcontext> options)
            : base(options) 
        { 

        }
     public DbSet<Guests> Guest { get; set; }
    }
    
}

