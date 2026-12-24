
using Shared_WPF;
using System.Windows;
using View_WPF;

namespace WPF_Launcher
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App
    {
        public ModWPFModel Model { get; set; }

        /// <summary>
        /// Start WPF
        /// </summary>
        /// <param name="e">Args for WPF</param>
        protected void OnStartup(object sender, StartupEventArgs e)
        {
            Model = new(new ViewManager(), new ViewModelManager());
            MainWindow = Model.ViewManager.ViewMain(Model.ViewModelManager.ViewModelMain());
            MainWindow.ShowDialog();
            Shutdown(0);
        }


        /// <summary>
        /// Exit WPF
        /// </summary>
        /// <param name="e">Args for WPF</param>
        protected override void OnExit(ExitEventArgs e)
        {
            base.OnExit(e);
            Model.ViewModelManager?.Dispose();
        }
    }
}
