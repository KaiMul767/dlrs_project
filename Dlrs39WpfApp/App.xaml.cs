using Dlrs00EntityLib;
using Dlrs31Wpfc00.General;
using System.Configuration;
using System.Data;
using System.Windows;

namespace Dlrs39WpfApp
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public static ISplashScreen splashScreen;
        private ManualResetEvent ResetSplashCreated;
        private Thread SplashThread;
        private string startParm;

        protected override void OnStartup(StartupEventArgs e)
        {
            //-------------------------------------------------------
            string[] args1 = Environment.GetCommandLineArgs();

            this.startParm = (args1.Length > 1 ? args1[1] : "NOTHING");
            this.startParm = (args1.Length > 1 ? args1[1] : "NOTHING");   // NOTHING  DOCVISIT  MEDSHOP
           

            if (CustomBaseInfo.VersionType == "0") // For 1 = Stop, 2 = Show -- Splash Screen
            {
                // ManualResetEvent acts as a block. It waits for a signal to be set.
                this.ResetSplashCreated = new ManualResetEvent(false);

                // Create a new thread for the splash screen to run on
                this.SplashThread = new Thread(this.ShowSplash);
                this.SplashThread.SetApartmentState(ApartmentState.STA);
                this.SplashThread.IsBackground = true;
                this.SplashThread.Name = "Splash Screen";
                this.SplashThread.Start();

                // Wait for the blocker to be signaled before continuing. This is essentially the same as: while(ResetSplashCreated.NotSet) {}
                this.ResetSplashCreated.WaitOne();
            }
            base.OnStartup(e);

        }

        private void ShowSplash()
        {
            AppSplashWindow1 animatedSplashScreenWindow = new AppSplashWindow1();
            animatedSplashScreenWindow.AddMessage("অ্যাপ্লিকেশনটি চালু হচ্ছে, দয়া করে অপেক্ষা করুন।");
            splashScreen = animatedSplashScreenWindow;

            // Show it
            animatedSplashScreenWindow.Show();

            // Now that the window is created, allow the rest of the startup to run
            this.ResetSplashCreated.Set();
            System.Windows.Threading.Dispatcher.Run();
        }

        private async void App_Startup(object sender, StartupEventArgs e)
        {
            var win1 = new AppMainWindow1();
            var swin1 = new AppSignInWindow1(win1);
            if (!swin1.IsVisible)
            {
                swin1.Show();
            }
            swin1.WindowState = WindowState.Normal;
            swin1.Activate();
            ////swin1.Topmost = true;
            ////swin1.Topmost = false;
            swin1.Focus();
        }
    }

}
