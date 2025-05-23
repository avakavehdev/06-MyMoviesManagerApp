using Microsoft.EntityFrameworkCore.Design;


namespace MM_WPF.Data
{
    public class MyDbContextFactory : IDesignTimeDbContextFactory<MyDbContext>
    {
        public MyDbContext CreateDbContext(string[] args)
        {
            return SetDatabase.BuildDatabase(DatabaseTypes.SQLServer);
        }
    }
}
