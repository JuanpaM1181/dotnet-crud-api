using Microsoft.EntityFrameworkCore;
using DotnetCrudApi.Models;

namespace DotnetCrudApi.Data;

public class GameDb : DbContext
{
    public GameDb(DbContextOptions<GameDb> options) : base(options) { }

    public DbSet<Game> Games => Set<Game>();
}
