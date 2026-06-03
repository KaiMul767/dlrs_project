using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Dlrs31Wpfc00.UserControls
{
    /// <summary>
    /// Interaction logic for XctkBanTextBox.xaml
    /// </summary>
    public partial class XctkBanTextBox : Xceed.Wpf.Toolkit.WatermarkTextBox
    {
        public XctkBanTextBox()
        {
            InitializeComponent();
        }

        private void BanNumberValidationTextBox(object sender, TextCompositionEventArgs e)
        {
            Regex regex = new Regex("[^০-৯./,+-]+");
            e.Handled = regex.IsMatch(e.Text);
        }
    }
}
