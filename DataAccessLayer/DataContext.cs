using System.Data.Entity;
using System.Data.SQLite;
using Model;

namespace DataAccessLayer
{
    /// <summary>
    /// Data context for Database of MinecraftMods
    /// </summary>
    public class DataContext : DbContext
    {
        public DbSet<MinecraftMod> MinecraftMods { get; set; }

        public DataContext() : base(new SQLiteConnection(DBConnection.ConnectionPath), true) { }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<MinecraftMod>().ToTable("Records");
            base.OnModelCreating(modelBuilder);
        }
    }
}
