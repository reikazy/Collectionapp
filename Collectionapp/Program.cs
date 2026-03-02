using CollectionApp.Forms;
using CollectionApp.Services;

namespace CollectionApp
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            using (var db = new AppDbContext())
            {
                db.Database.EnsureCreated();
            }
            Application.Run(new MainForm());
        }
    }
}
