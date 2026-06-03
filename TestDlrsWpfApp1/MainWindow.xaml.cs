using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Windows.Devices.Geolocation;
using Dlrs00EntityLib;
namespace TestDlrsWpfApp1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void MenuItem_Click(object sender, RoutedEventArgs e)
        {
            string uid1 = ((MenuItem)sender).Uid;
            UserControl uc1 = new UserControl();
            switch (uid1)
            {
                case "JWTOKEN": uc1 = new ucConnTest1(); break;
                case "ZONE":
                    Microsoft.VisualBasic.Interaction.Beep();
                    string userInput = Microsoft.VisualBasic.Interaction.InputBox("Please enter the OTP send to you as SMS :", CustomBaseInfo.AppTitle, "");
                    if(userInput.Trim().Length > 0 ) 
                        MessageBox.Show($"You entered: {userInput}");
                    if(userInput == "5555")
                        uc1 = new ucDataTest1();
                    break;

            }
            this.stkpUc1.Children.Clear();
            this.stkpUc1.Children.Add(uc1);
        }
    }
}