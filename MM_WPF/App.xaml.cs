using MM_WPF.Data;
using System.Windows;

namespace MM_WPF
{
    public partial class App : Application
    {
        public static MyDbContext MovieDBContext;

        protected override void OnStartup(StartupEventArgs e)
        {
            MovieDBContext = SetDatabase.BuildDatabase(DatabaseTypes.SQLServer);
        }
    }
}
