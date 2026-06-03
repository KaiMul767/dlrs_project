using Dlrs00EntityLib;
using Dlrs06AppUil;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Net;
using System.Net.Http;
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

namespace Dlrs31Wpfc00.General
{
    /// <summary>
    /// Interaction logic for ucUtilitySMS101Msg.xaml
    /// </summary>
    public partial class ucUtilitySMS101Msg : System.Windows.Controls.UserControl
    {
        private bool FrmInitialized = false;
   
        public ucUtilitySMS101Msg()
        {
            InitializeComponent();
        }
        private void UserControl_Initialized(object sender, EventArgs e)
        {
            if (DesignerProperties.GetIsInDesignMode(this))
                return;
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            if (DesignerProperties.GetIsInDesignMode(this))
                return;
            if (!this.FrmInitialized)
            {
                this.FrmInitialized = true;
            }
        }
        private async void btnSendSMS01_Click(object sender, RoutedEventArgs e)
        {
            string zonecode1 = CustomBaseInfo.AppComCode;
            string pnNo1 = CustomFunctions.UnicodeNumBan2Eng(this.txtPhone1.Text.Trim());// "01817008825";
            string msgbody1a = CustomFunctions.RemoveExtraSpaces(this.txtSMS1.Text.Trim());// "Hello Test";

       

            if (pnNo1.Length > 0)
            {
                await WpfProcessClass.UpdateShortMessageThroughAPI(msgsendto1: pnNo1, msgref1: "Test Message", msgbody1: msgbody1a);  // SMS Log Entry
                //this.txtbRes.Text = "Message sent successfully. Thank you.";
            }
        }

        private void btnSendSMS01u_Click(object sender, RoutedEventArgs e)
        {
            
        }
        private async void btnSendSMS02_Click(object sender, RoutedEventArgs e)
        {
            
        }
        private async void btnSendSMS02u_Click(object sender, RoutedEventArgs e)
        {
            
        }
             
        private void btnSendSMS01m_Click(object sender, RoutedEventArgs e)
        {
           
        }

        private async void btnSendSMS02m_Click(object sender, RoutedEventArgs e)
        {
     
        }
     
    }
}
