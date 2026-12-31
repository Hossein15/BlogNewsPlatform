using Microsoft.EntityFrameworkCore;
namespace Framework.Infrastructure;
public abstract class ModuleDbContext(DbContextOptions options) : DbContext(options) { }
