namespace SchoolManagementSystem;
public partial class App : System.Windows.Application
{
    protected override void OnStartup(System.Windows.StartupEventArgs e)
    {
        base.OnStartup(e);
        Data.Database.Initialize();
        Services.LocalAutoBackupService.Start();
    }
}
