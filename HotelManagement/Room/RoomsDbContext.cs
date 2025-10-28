using Microsoft.EntityFrameworkCore;

namespace HotelManagement.Room
{
    public class RoomsDbContext: DbContext
    {
        public RoomsDbContext(DbContextOptions<RoomsDbContext> actions) : base(actions) 
        {

        }
        public DbSet<Rooms>Rooms { get; set; }
    }
}
