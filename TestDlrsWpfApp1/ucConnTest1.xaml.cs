using Dlrs00EntityLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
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
using Windows.Devices.Geolocation;
namespace TestDlrsWpfApp1
{
    /// <summary>
    /// Interaction logic for ucConnTest1.xaml
    /// </summary>
    public partial class ucConnTest1 : UserControl
    {
        LocationService _service;

        public ucConnTest1()
        {
            InitializeComponent();
        }

        private async void btnCheckJwt_Click(object sender, RoutedEventArgs e)
        {
            string userid1 = this.txtUserid1.Text.Trim();
            string userpwd1 = this.pwbuser1.Password.Trim();
            if (CustomBaseInfo.DlrsApiClient.BaseAddress == null)
                CustomBaseInfo.ConnectApi();
            string msg1 = await CustomBaseInfo.GetApiToken(userid1, userpwd1);
            MessageBox.Show(msg1);

        }

        private async void btnCheckLocation_Click(object sender, RoutedEventArgs e)
        {
            _service = new LocationService();
            var position = await _service.GetCurrentLocationAsync();
            var latitude = position.Coordinate.Point.Position.Latitude;
            var longitude = position.Coordinate.Point.Position.Longitude;

            txtbLatLon.Text = "Lat: " + latitude.ToString() + ", Lon: " + longitude.ToString();
            //longV.Text = longitude.ToString();

        }
    }


    public class LocationService
    {
        public async Task<Geoposition> GetCurrentLocationAsync()
        {
            var accessStatus = await Geolocator.RequestAccessAsync();

            if (accessStatus != GeolocationAccessStatus.Allowed)
                throw new Exception("Location access denied.");

            var geolocator = new Geolocator { DesiredAccuracy = PositionAccuracy.High };
            return await geolocator.GetGeopositionAsync();
        }
    }

}
