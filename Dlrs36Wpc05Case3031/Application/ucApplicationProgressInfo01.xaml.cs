using Dlrs00EntityLib;
using Dlrs06AppUil;
using Dlrs31Wpfc00;
using System;
using System.Collections.Generic;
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

namespace Dlrs36Wpc05Case3031.Application
{
    /// <summary>
    /// Interaction logic for ucApplicationProgressInfo01.xaml
    /// </summary>
    public partial class ucApplicationProgressInfo01 : UserControl
    {
        private uimLisGeneral uimGen1 = new uimLisGeneral();
        private uimLscCase3031 uimLsc1 = new uimLscCase3031();
        private string rptLevel;


        public ucApplicationProgressInfo01()
        {
            InitializeComponent();
            LoadDefaultDate();
            xctk_dtpTo.Value = DateTime.Now;

        }

        private async void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            await Objects_On_Init();
        }

        private async Task<bool> Objects_On_Init()
        {
            //this.xctk_dtpFrom.Text = "01-Jul-2019";
            //this.xctk_dtpTo.Text = DateTime.Today.ToString("dd-MMM-yyyy");
            //this.stkpLevelWiseReport.Visibility = Visibility.Collapsed;
            //this.stkpUserWiseReport.Visibility = Visibility.Collapsed;
            this.cmbRptName_SelectionChanged(null, null);
           

            //this.dgvZoneList.ItemsSource = WpfLsAdminClass.AllZoneInfList;
            this.cmbZone.Items.Add(new ComboBoxItem() { Content = "সকল জোন", Tag = "ALLZONES", Uid = "DLRSLSINF_0000SYSDB" });
            foreach (var item in CustomBaseInfo.AllZoneInfList)
            {
                this.cmbZone.Items.Add(new ComboBoxItem() { Content = item.comsnam, Tag = item.comcod, Uid = item.zonedbname });
            }

            return await Task.FromResult(true);
        }

        private void dgvProgress_LoadingRow(object sender, DataGridRowEventArgs e)
        {
            var item = e.Row.Item as ProgressData;
            if (item != null)
            {
                var groupKey = GetGroupKey(item);
                var previousItem = e.Row.GetIndex() > 0 ? dgvProgress.Items[e.Row.GetIndex() - 1] as ProgressData : null;
                var nextItem = e.Row.GetIndex() < dgvProgress.Items.Count - 1 ? dgvProgress.Items[e.Row.GetIndex() + 1] as ProgressData : null;

                var previousGroupKey = previousItem != null ? GetGroupKey(previousItem) : null;
                var nextGroupKey = nextItem != null ? GetGroupKey(nextItem) : null;

                e.Row.BorderBrush = Brushes.Black;
                e.Row.BorderThickness = new Thickness(0); // Reset border thickness

                switch (rptLevel)
                {
                    case "TOTAL":
                        ApplyBordersForTotal(e, groupKey, previousGroupKey, nextGroupKey);
                        break;
                    case "ZILA":
                        ApplyBordersForZila(e, groupKey, previousGroupKey, nextGroupKey);
                        break;
                    case "UPAZILA":
                        ApplyBordersForUpazila(e, groupKey, previousGroupKey, nextGroupKey);
                        break;
                    case "MOUZA":
                        ApplyBordersForMouza(e, groupKey, previousGroupKey, nextGroupKey);
                        break;
                }
            }
        }

        private void ApplyBordersForTotal(DataGridRowEventArgs e, string groupKey, string previousGroupKey, string nextGroupKey)
        {
            if (previousGroupKey != groupKey)
            {
                e.Row.BorderThickness = new Thickness(0, 1, 0, 0); // Top border
            }

            if (nextGroupKey != groupKey)
            {
                e.Row.BorderThickness = new Thickness(0, 0, 0, 1); // Bottom border
            }

            if (previousGroupKey != groupKey && nextGroupKey != groupKey)
            {
                e.Row.BorderThickness = new Thickness(0, 1, 0, 1); // Full border
            }
        }

        private void ApplyBordersForZila(DataGridRowEventArgs e, string groupKey, string previousGroupKey, string nextGroupKey)
        {
            if (previousGroupKey != groupKey)
            {
                e.Row.BorderThickness = new Thickness(0, 1, 0, 0); // Top border
            }

            if (nextGroupKey != groupKey)
            {
                e.Row.BorderThickness = new Thickness(0, 0, 0, 1); // Bottom border
            }

            if (previousGroupKey != groupKey && nextGroupKey != groupKey)
            {
                e.Row.BorderThickness = new Thickness(0, 1, 0, 1); // Full border
            }
        }

        private void ApplyBordersForUpazila(DataGridRowEventArgs e, string groupKey, string previousGroupKey, string nextGroupKey)
        {
            if (previousGroupKey != groupKey)
            {
                e.Row.BorderThickness = new Thickness(0, 1, 0, 0); // Top border
            }

            if (nextGroupKey != groupKey)
            {
                e.Row.BorderThickness = new Thickness(0, 0, 0, 1); // Bottom border
            }

            if (previousGroupKey != groupKey && nextGroupKey != groupKey)
            {
                e.Row.BorderThickness = new Thickness(0, 1, 0, 1); // Full border
            }
        }

        private void ApplyBordersForMouza(DataGridRowEventArgs e, string groupKey, string previousGroupKey, string nextGroupKey)
        {
            if (previousGroupKey != groupKey)
            {
                e.Row.BorderThickness = new Thickness(0, 1, 0, 0); // Top border
            }

            if (nextGroupKey != groupKey)
            {
                e.Row.BorderThickness = new Thickness(0, 0, 0, 1); // Bottom border
            }

            if (previousGroupKey != groupKey && nextGroupKey != groupKey)
            {
                e.Row.BorderThickness = new Thickness(0, 1, 0, 1); // Full border
            }
        }

        private string GetGroupKey(ProgressData item)
        {
            switch (rptLevel)
            {
                case "TOTAL":
                    return item.COMSNAM;
                case "ZILA":
                    return item.ZILA_UNITNAM;
                case "UPAZILA":
                    return item.UPAZILA_UNITNAM;
                case "MOUZA":
                    return item.MOUZA_UNITNAM;
                default:
                    return null;
            }
        }

        private void LoadDefaultDate()
        {
            xctk_dtpFrom.Value = DateTime.Now.AddDays(-7);
        }

        private void btnShowApplyList_Click(object sender, RoutedEventArgs e)
        {

        }

        private void cmbRptName_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }
        private async void btnGenerateRpt_Click(object sender, RoutedEventArgs e)
        {
            dgvProgress.ItemsSource = "";
            DateTime? fromDate = xctk_dtpFrom.Value;
            DateTime? toDate = xctk_dtpTo.Value;

            // Check if dates are selected
            if (fromDate == null || toDate == null)
            {
                MessageBox.Show("Please select both the 'From' and 'To' dates.");
                return;
            }

            ComboBoxItem selectedLevelItem = cmbRptLevel.SelectedItem as ComboBoxItem;
            rptLevel = selectedLevelItem != null ? selectedLevelItem.Uid : "Not selected"; // Assign to class-level variable

            ComboBoxItem selectedZoneItem = cmbZone.SelectedItem as ComboBoxItem;
            string selectedZone = selectedZoneItem != null ? selectedZoneItem.Tag.ToString() : "Not selected";

            var parms = uimLsc1.SetParamProgressInfo01(
                selectedZone,
                fromDate.Value.ToString("yyyy-MM-dd"),
                toDate.Value.ToString("yyyy-MM-dd"),
                rptLevel
            );

            try
            {
                string jsonResult = await WpfProcessClass.GetDlrsAppJsonData(parms);
                if (jsonResult != null)
                {
                    int slCounter = 1;
                    List<ProgressData> ProgressList = CustomFunctions.JsonStringToList<ProgressData>(jsonResult, "Table");

                    // Group and color the data based on the selected report level
                    GroupAndColorData(ProgressList, rptLevel);

                    foreach (var item in ProgressList)
                    {
                        item.SL = slCounter++;
                    }

                    dgvProgress.ItemsSource = ProgressList;
                }
                else
                {
                    Xceed.Wpf.Toolkit.MessageBox.Show("ডাটা পাওয়া যায় নাই", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}\nStack Trace: {ex.StackTrace}");
            }
        }


        private void GroupAndColorData(List<ProgressData> data, string reportLevel)
        {
            List<IGrouping<string, ProgressData>> groups = new List<IGrouping<string, ProgressData>>();

            if (reportLevel == "TOTAL")
            {
                groups = data.GroupBy(d => d.COMSNAM).ToList();
            }
            else if (reportLevel == "ZILA")
            {
                groups = data.GroupBy(d => d.ZILA_UNITNAM).ToList();
            }
            else if (reportLevel == "UPAZILA")
            {
                groups = data.GroupBy(d => d.UPAZILA_UNITNAM).ToList();
            }
            else if (reportLevel == "MOUZA")
            {
                groups = data.GroupBy(d => d.MOUZA_UNITNAM).ToList();
            }

            ApplyRandomColors(groups);
        }

        private void ApplyRandomColors(IEnumerable<IGrouping<string, ProgressData>> groups)
        {
            var colors = new List<Color>
            {
                (Color)ColorConverter.ConvertFromString("#DAF9EA"),
                (Color)ColorConverter.ConvertFromString("#f9fbe7"),
                (Color)ColorConverter.ConvertFromString("#e8f5e9"),
                (Color)ColorConverter.ConvertFromString("#e0f7fa"),
                (Color)ColorConverter.ConvertFromString("#e8eaf6"),
                (Color)ColorConverter.ConvertFromString("#ede7f6"),
                (Color)ColorConverter.ConvertFromString("#efebe9"),
            };

            var random = new Random();
            var shuffledColors = colors.OrderBy(c => random.Next()).ToList();

            int colorIndex = 0;
            foreach (var group in groups)
            {
                Color groupColor = shuffledColors[colorIndex % shuffledColors.Count];

                foreach (var item in group)
                {
                    item.RowColor = new SolidColorBrush(groupColor);
                }

                colorIndex++;
            }
        }
        public class ProgressData
        {
            public int SL { get; set; }
            public string UNITCOD { get; set; }
            public string RESCODE { get; set; }
            public string RESDESC { get; set; }
            public string COMSNAM { get; set; }
            public string ZILA_UNITNAM { get; set; }
            public string UPAZILA_UNITNAM { get; set; }
            public string MOUZA_UNITNAM { get; set; }
            public int CountManjur { get; set; }
            public int CountNamanjur { get; set; }
            public int CountMultubi { get; set; }
            public int CountKharij { get; set; }
            public SolidColorBrush RowColor { get; set; }

        }


    }
}
