using Microsoft.EntityFrameworkCore;

namespace MM_WPF.Data
{
    public static class SetDatabase
    {
        public static MyDbContext BuildDatabase(DatabaseTypes dbType)
        {
            var optionsBuilder = new DbContextOptionsBuilder<MyDbContext>();

            if (dbType == DatabaseTypes.SQLite)
            {
                optionsBuilder.UseSqlite(CoreSettings.ConnectionStringSQLite);
            }
            else if (dbType == DatabaseTypes.SQLServer)
            {
                optionsBuilder.UseSqlServer(CoreSettings.ConnectionStringSQLServer);
            }

            return new MyDbContext(optionsBuilder.Options);
        }
    }
    public enum DatabaseTypes
    {
        SQLite = 0,
        SQLServer = 1,
        MySQL = 2
    }
}
