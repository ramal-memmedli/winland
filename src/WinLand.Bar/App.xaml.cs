using System.Configuration;
using System.Data;
using System.Windows;

namespace WinLand.Bar
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public App()
        {
            AppDomain.CurrentDomain.UnhandledException += (s, e) =>
            {
                MessageBox.Show(e.ExceptionObject.ToString());
            };

            DispatcherUnhandledException += (s, e) =>
            {
                MessageBox.Show(e.Exception.ToString());
                e.Handled = true;
            };

        }
    }

}
