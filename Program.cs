namespace Dictator;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        Config config;
        try
        {
            config = Config.Load();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Dictator — Configuration Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        Application.Run(new TrayApp(config));
    }
}
