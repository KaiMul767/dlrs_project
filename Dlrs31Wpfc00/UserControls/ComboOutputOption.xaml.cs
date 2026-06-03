using Dlrs00EntityLib;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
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
    /// Interaction logic for ComboOutputOption.xaml
    /// </summary>
    public partial class ComboOutputOption : System.Windows.Controls.ComboBox
    {
        public ComboOutputOption()
        {
            InitializeComponent();

        }

        private void ComboBox_Initialized(object sender, EventArgs e)        
        {
            if (DesignerProperties.GetIsInDesignMode(this))
                return;
            //CustomBaseInfo.OutputOptionsList = CustomFunctions.JsonStringToList<CustomClasses.OutputOptions>(JsonDs1a, "TblOutOpt");
            this.Items.Clear();
            foreach (var item in CustomBaseInfo.OutputOptionsList)
            {
                var dynamicColor = (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(item.foreground.ToString());
                ComboBoxItem item1a = new ComboBoxItem() { Content = item.content, Foreground = new SolidColorBrush(dynamicColor), Tag = item.tag, ToolTip = item.tooltip  };
                this.Items.Add(item1a);
            }
            this.SelectedIndex = 0;
            ContextMenu ctm1 = new ContextMenu();
            int i = 0;
            foreach (ComboBoxItem item in this.Items)
            {
                MenuItem mi1 = new MenuItem() { Header = item.Content, Tag = item.Tag, Uid = i.ToString() };
                mi1.Click += mi1_Click;
                ctm1.Items.Add(mi1);
                i++;
            }
            this.ContextMenu = ctm1;
        }

        private void mi1_Click(object sender, RoutedEventArgs e)
        {
            this.SelectedIndex = int.Parse(((MenuItem)sender).Uid.ToString());
            this.Uid = ((MenuItem)sender).Tag.ToString();
        }

        public void ComboBox_ContextMenuOpening(object sender, ContextMenuEventArgs e)
        {
            this.Uid = "NONE";
        }

        private void ComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if(this.SelectedItem != null) 
                this.Foreground = ((ComboBoxItem)this.SelectedItem).Foreground;
        }
    }
}
