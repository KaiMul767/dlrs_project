using Dlrs00EntityLib;
using Dlrs06AppUil;
using GMap.NET;
using GMap.NET.MapProviders;
using GMap.NET.WindowsForms;
using GMap.NET.WindowsForms.Markers;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using ProjNet.CoordinateSystems;
using ProjNet.CoordinateSystems.Transformations;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Dlrs33Wpfc02General.MapInfo
{
    public partial class JsonViwerWindow : UserControl
    {
        public List<CustomViewClasses.PlotDataListViewItem> PlotDataListMap = new List<CustomViewClasses.PlotDataListViewItem>();
        GMarkerGoogle tooltipMarker;
        private bool isRightMouseDown = false;
        private PointLatLng lastMousePosition;
        public GMapOverlay geoJsonOverlay;
        public event EventHandler GeoJsonLoaded;
        public GMapPolygon lastClickedPolygon;
        private List<PointLatLng> linepoints;
        public GMapPolygon SelectedPolygon;// { get; set; }
        public EventHandler<string> PolygonClicked;
        private bool isLeftMouseDown = false;

        public JsonViwerWindow()
        {
            InitializeComponent();
            geoJsonOverlay = new GMapOverlay("geoJsonOverlay");
            {
                if (gMapControl1 == null)
                {
                    MessageBox.Show("gMapControl1 is null. Check your form designer.");
                    return;
                }
            }

            gMapControl1.Overlays.Add(geoJsonOverlay);
            gMapControl1.MapProvider = GMap.NET.MapProviders.GoogleMapProvider.Instance;
            GMap.NET.GMaps.Instance.Mode = GMap.NET.AccessMode.ServerOnly;
            gMapControl1.Position = new GMap.NET.PointLatLng(23.6850, 90.3563); // Coordinates for the center of Bangladesh
            gMapControl1.MouseMove += GMapControl1_MouseMove;
            gMapControl1.MinZoom = 1;
            gMapControl1.MaxZoom = 20;
            gMapControl1.Zoom = 5;
            gMapControl1.OnPolygonClick += GMapControl1_OnPolygonClick;
            gMapControl1.MouseWheel += GMapControl1_MouseWheel;
            gMapControl1.MouseDown += GMapControl1_MouseDown;
            gMapControl1.MouseUp += GMapControl1_MouseUp;
        }

        private void Openmap_Click(object sender, System.EventArgs e)
        {
            gMapControl1.MapProvider = OpenCycleTransportMapProvider.Instance;
            gMapControl1.ReloadMap();
            foreach (var marker in geoJsonOverlay.Markers)
            {
                if (marker is GMapMarkerWithText textMarker)
                {
                    textMarker.TextColor = Color.Black;
                }
            }
        }
        private void GMapControl1_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                isRightMouseDown = false;
                lastMousePosition = PointLatLng.Empty;
            }
        }

        private void GMapControl1_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                isRightMouseDown = true;
                lastMousePosition = gMapControl1.FromLocalToLatLng(e.X, e.Y);
            }
        }

        private void GMapControl1_MouseWheel(object sender, MouseEventArgs e)
        {
            gMapControl1_OnMouseWheel(sender, e);
        }

        private void gMapControl1_OnMouseWheel(object sender, MouseEventArgs e)
        {
            if (e.Delta > 0)
            {
                gMapControl1.Zoom += 1;
            }
            else if (e.Delta < 0)
            {
                gMapControl1.Zoom -= 1;
            }
        }

        private void GMapControl1_MouseMove(object sender, MouseEventArgs e)
        {
            PointLatLng mousePosition = gMapControl1.FromLocalToLatLng(e.X, e.Y);
            bool mouseInsidePolygon = false;


            if (this.isLeftMouseDown)
            {
                if (this.lastMousePosition != null)
                {
                    PointLatLng currentMousePosition = gMapControl1.FromLocalToLatLng(e.X, e.Y);
                    double deltaX = currentMousePosition.Lng - this.lastMousePosition.Lng;
                    double deltaY = currentMousePosition.Lat - this.lastMousePosition.Lat;
                    gMapControl1.Position = new PointLatLng(gMapControl1.Position.Lat - deltaY, gMapControl1.Position.Lng - deltaX);
                    this.lastMousePosition = currentMousePosition;
                }
            }
            foreach (var polygon in geoJsonOverlay.Polygons)
            {
                if (polygon.IsInside(mousePosition))
                {
                    mouseInsidePolygon = true;
                    string currentDagNumber = polygon.Tag as string;

                    if (this.PlotDataListMap != null && this.PlotDataListMap.Any())
                    {
                        var plotItem = this.PlotDataListMap.FirstOrDefault(p => p.pltnum == currentDagNumber);
                        if (plotItem != null)
                        {
                            ShowTooltipMarker(mousePosition, currentDagNumber, plotItem.pltarea, plotItem.luname, plotItem.lutype);
                            return;
                        }
                    }
                }
            }

            if (!mouseInsidePolygon)
            {
                this.ClearTooltipMarker();
            }
        }

        private void ShowTooltipMarker(PointLatLng position, string dagNumber1, string totalplot1, string luname1, string lutype1)
        {
            this.ClearTooltipMarker();

            string dagnumlabel = "প্লট/দাগ নম্বর";
            string totalarealbl = "মোট জমি";
            string lunamestatus = "জমির শ্রেণী";
            string lutypestatus = "কৃষি/অকৃষি";

            this.tooltipMarker = new GMarkerGoogle(position, GMarkerGoogleType.red_dot);
            this.tooltipMarker.ToolTipText = $"\n{dagnumlabel}: {dagNumber1}\n{totalarealbl}: {totalplot1}\n{lunamestatus}: {luname1}\n{lutypestatus}:{lutype1}\n";
            this.tooltipMarker.ToolTipMode = MarkerTooltipMode.OnMouseOver;
            this.geoJsonOverlay.Markers.Add(this.tooltipMarker);
        }

        private void ClearTooltipMarker()
        {
            if (this.tooltipMarker != null && this.geoJsonOverlay.Markers.Contains(this.tooltipMarker))
            {
                this.geoJsonOverlay.Markers.Remove(this.tooltipMarker);
                this.tooltipMarker.Dispose();
                this.tooltipMarker = null;
            }
        }

        private void GMapControl1_OnPolygonClick(GMapPolygon item, MouseEventArgs e)
        {
            if (this.SelectedPolygon != null)
            {
                this.SelectedPolygon.Fill = new SolidBrush(Color.Transparent);
                //this.SelectedPolygon.Stroke.Color = Color.FromArgb(0xFF, 0x9F, 0x2A); // Revert to original Stroke color
                this.SelectedPolygon.Stroke.Color = this.SelectedPolygon.Tag is Color originalColor
                   ? originalColor
                   : (this.SelectedPolygon is MyPolygon prevPolygon && PlotDataListMap.Any(p => p.pltnum == prevPolygon.DagNo)
                       ? Color.FromArgb(0xFF, 0x9F, 0x2A) : Color.Red);
            }

            if (item != null && item is MyPolygon myPolygon) // Check if item is MyPolygon
            {
                myPolygon.Tag = myPolygon.Stroke.Color;
                myPolygon.Fill = new SolidBrush(Color.FromArgb(125, Color.Blue));
                myPolygon.Stroke.Color = Color.Blue;
                this.SelectedPolygon = myPolygon;
                string dagNumber = myPolygon.DagNo;
                this.PolygonClicked?.Invoke(this, dagNumber);

                if (myPolygon.Points != null && myPolygon.Points.Count > 0)
                {
                    this.gMapControl1.Position = myPolygon.Points.First();
                    this.gMapControl1.Zoom = 18;
                }
            }
        }

        public void LoadGeoJSON(string Jsondata)
        {
            var geoJsonObject = JsonConvert.DeserializeObject<JObject>(Jsondata);
            var featuresArray = geoJsonObject["features"] as JArray;
            var crs = geoJsonObject["crs"]?["properties"]?["name"]?.ToString();

            ICoordinateTransformation transform = null;
            if (!string.IsNullOrEmpty(crs) && crs.Contains("EPSG:32646"))
            {
                var csFactory = new CoordinateSystemFactory();
                var ctFactory = new CoordinateTransformationFactory();

                var sourceCs = csFactory.CreateFromWkt(CoordinateSystemWkt.EPSG32646);
                var targetCs = GeographicCoordinateSystem.WGS84;

                transform = ctFactory.CreateFromCoordinateSystems(sourceCs, targetCs);
            }

            if (featuresArray != null)
            {
                double minLongitude = double.MaxValue;
                double maxLongitude = double.MinValue;
                double minLatitude = double.MaxValue;
                double maxLatitude = double.MinValue;

                foreach (var feature in featuresArray)
                {
                    var geometry = feature["geometry"];
                    var properties = feature["properties"];
                    var coordinatesArray = GetCoordinates(geometry["coordinates"], transform);
                    if (geometry != null)
                    {
                        var type = geometry["type"].ToString();
                        if (type == "Polygon" || type == "MultiPolygon")
                        {
                            this.AddPolygonToMap(coordinatesArray, properties);
                        }
                    }
                    this.UpdateBoundingBox(coordinatesArray, ref minLongitude, ref maxLongitude, ref minLatitude, ref maxLatitude);
                }

                this.gMapControl1.Refresh();
                this.ZoomToBoundingBox(minLongitude, maxLongitude, minLatitude, maxLatitude);
            }
            this.OnGeoJsonLoaded();
        }

        private void UpdateBoundingBox(List<List<double>> coordinatesArray, ref double minLongitude, ref double maxLongitude, ref double minLatitude, ref double maxLatitude)
        {
            foreach (var coordinates in coordinatesArray)
            {
                minLongitude = Math.Min(minLongitude, coordinates[0]);
                maxLongitude = Math.Max(maxLongitude, coordinates[0]);
                minLatitude = Math.Min(minLatitude, coordinates[1]);
                maxLatitude = Math.Max(maxLatitude, coordinates[1]);
            }
        }

        private void AddPolygonToMap(List<List<double>> coordinates, JToken properties)
        {
            var points = coordinates.Select(coord => new PointLatLng(coord[1], coord[0])).ToList();
            var currentDagNo = properties?["Dag_No"]?.ToString();
            bool isInPlotDataList = PlotDataListMap.Any(p => p.pltnum == currentDagNo);
            var fillColor = GetFillColorForProcessStep();
            var strokeColor = GetStrokeColorForProcessStep(isInPlotDataList);

            var myPolygon = new MyPolygon(points, "Polygon")
            {
                Fill = new SolidBrush(fillColor),
                Stroke = new Pen(strokeColor, 2),
                IsHitTestVisible = true,
                DagNo = currentDagNo
            };

            GMapMarkerWithText label = new GMapMarkerWithText(
                new PointLatLng(myPolygon.Points.Average(p => p.Lat), myPolygon.Points.Average(p => p.Lng)),
                currentDagNo, new Font(FontFamily.GenericSansSerif, 9))
            {
                Position = new PointLatLng(myPolygon.Points.Average(p => p.Lat), myPolygon.Points.Average(p => p.Lng)),
                PolygonReference = myPolygon,
                TextColor = Color.Black
            };

            myPolygon.Tag = currentDagNo;
            geoJsonOverlay.Markers.Add(label);
            geoJsonOverlay.Polygons.Add(myPolygon);
        }

        private Color GetStrokeColorForProcessStep(bool isInPlotDataList)
        {
            return isInPlotDataList ? Color.FromArgb(0xFF, 0x9F, 0x2A) : Color.Red;
        }

        private Color GetFillColorForProcessStep()
        {
            return Color.FromArgb(0, Color.Green);
        }

        protected virtual void OnGeoJsonLoaded()
        {
            GeoJsonLoaded?.Invoke(this, EventArgs.Empty);
        }

        private void ZoomToBoundingBox(double minLongitude, double maxLongitude, double minLatitude, double maxLatitude)
        {
            // Calculate the center of the bounding box
            double centerLatitude = (minLatitude + maxLatitude) / 2;
            double centerLongitude = (minLongitude + maxLongitude) / 2;
            // Calculate the zoom level based on the bounding box dimensions
            double boundingBoxWidth = maxLongitude - minLongitude;
            double boundingBoxHeight = maxLatitude - minLatitude;
            // Choose a padding factor to add some margin around the bounding box
            double paddingFactor = 1.1; // Adjust this factor based on your preference

            // Choose the zoom level based on the bounding box dimensions and padding
            double zoomLevelWidth = this.gMapControl1.ViewArea.WidthLng / boundingBoxWidth * paddingFactor;
            double zoomLevelHeight = this.gMapControl1.ViewArea.HeightLat / boundingBoxHeight * paddingFactor;

            // Set the view to the calculated center and zoom level
            this.gMapControl1.Position = new GMap.NET.PointLatLng(centerLatitude, centerLongitude);
            double zoomLevel = Math.Min(zoomLevelWidth, zoomLevelHeight);

            // Cap the zoom level to prevent excessive zoom-out
            double maxZoomLevel = 17; // Adjust this value based on your preference
            this.gMapControl1.Zoom = Math.Max(this.gMapControl1.MinZoom, Math.Max(zoomLevel, maxZoomLevel));
            if (this.gMapControl1.Zoom > 17)
            {
                this.gMapControl1.Zoom = 17;
            }

            // Refresh the map
            this.gMapControl1.Refresh();
        }

        public List<List<double>> GetCoordinates(JToken coordinates, ICoordinateTransformation transform)
        {
            var coordinatesList = new List<List<double>>();
            if (coordinates.Type == JTokenType.Array)
            {
                var depth = GetArrayDepth(coordinates);

                switch (depth)
                {
                    case 3:
                        coordinatesList = coordinates.ToObject<List<List<List<double>>>>()
                            .SelectMany(list => list)
                            .Select(coord => TransformCoordinate(coord, transform))
                            .ToList();
                        break;
                    case 4:
                        coordinatesList = coordinates.ToObject<List<List<List<List<double>>>>>()
                            .SelectMany(list => list.SelectMany(subList => subList))
                            .Select(coord => TransformCoordinate(coord, transform))
                            .ToList();
                        break;
                    case 5:
                        coordinatesList = coordinates.ToObject<List<List<List<List<List<double>>>>>>()
                            .SelectMany(list => list.SelectMany(subList => subList.SelectMany(innerList => innerList)))
                            .Select(coord => TransformCoordinate(coord, transform))
                            .ToList();
                        break;
                    default:
                        coordinatesList = coordinates.ToObject<List<List<double>>>()
                            .Select(coord => TransformCoordinate(coord, transform))
                            .ToList();
                        break;
                }
            }
            return coordinatesList;
        }

        private List<double> TransformCoordinate(List<double> coord, ICoordinateTransformation transform)
        {
            if (transform != null)
            {
                var transformedCoord = transform.MathTransform.Transform(new double[] { coord[0], coord[1] });
                return new List<double> { transformedCoord[0], transformedCoord[1] };
            }
            return coord;
        }

        private int GetArrayDepth(JToken token)
        {
            if (token.Type != JTokenType.Array) return 0;
            int depth = 0;
            var current = token;
            while (current.Type == JTokenType.Array)
            {
                depth++;
                current = current.First;
            }
            return depth;
        }

        private void SwitchToSatelliteButton_Click(object sender, EventArgs e)
        {
            gMapControl1.MapProvider = GoogleSatelliteMapProvider.Instance;
            gMapControl1.ReloadMap();
            foreach (var marker in geoJsonOverlay.Markers)
            {
                if (marker is GMapMarkerWithText textMarker)
                {
                    textMarker.TextColor = Color.White;
                }
            }
        }

        private void SwitchToNormalButton_Click(object sender, EventArgs e)
        {
            gMapControl1.MapProvider = GoogleMapProvider.Instance;
            gMapControl1.ReloadMap();
            foreach (var marker in geoJsonOverlay.Markers)
            {
                if (marker is GMapMarkerWithText textMarker)
                {
                    textMarker.TextColor = Color.Black;
                }
            }
        }


        // Add this class to define the EPSG:32646 coordinate system
        public static class CoordinateSystemWkt
        {
            public const string EPSG32646 = @"
                    PROJCS[""WGS 84 / UTM zone 46N"",
                    GEOGCS[""WGS 84"",
                    DATUM[""World Geodetic System 1984"",
                    SPHEROID[""WGS 84"",6378137,298.257223563,
                    AUTHORITY[""EPSG"",""7030""]],
                    AUTHORITY[""EPSG"",""6326""]],
                    PRIMEM[""Greenwich"",0,
                    AUTHORITY[""EPSG"",""8901""]],
                    UNIT[""degree"",0.01745329251994328,
                    AUTHORITY[""EPSG"",""9122""]],
                    AUTHORITY[""EPSG"",""4326""]],
                    UNIT[""metre"",1,
                    AUTHORITY[""EPSG"",""9001""]],
                    PROJECTION[""Transverse_Mercator""],
                    PARAMETER[""latitude_of_origin"",0],
                    PARAMETER[""central_meridian"",93],
                    PARAMETER[""scale_factor"",0.9996],
                    PARAMETER[""false_easting"",500000],
                    PARAMETER[""false_northing"",0],
                    AUTHORITY[""EPSG"",""32646""],
                    AXIS[""Easting"",EAST],
                    AXIS[""Northing"",NORTH]]";


            public const string EPSG32645 = @"
        PROJCS[""WGS 84 / UTM zone 45N"",
        GEOGCS[""WGS 84"",
        DATUM[""World Geodetic System 1984"",
        SPHEROID[""WGS 84"",6378137,298.257223563,
        AUTHORITY[""EPSG"",""7030""]],
        AUTHORITY[""EPSG"",""6326""]],
        PRIMEM[""Greenwich"",0,
        AUTHORITY[""EPSG"",""8901""]],
        UNIT[""degree"",0.01745329251994328,
        AUTHORITY[""EPSG"",""9122""]],
        AUTHORITY[""EPSG"",""4326""]],
        UNIT[""metre"",1,
        AUTHORITY[""EPSG"",""9001""]],
        PROJECTION[""Transverse_Mercator""],
        PARAMETER[""latitude_of_origin"",0],
        PARAMETER[""central_meridian"",87],
        PARAMETER[""scale_factor"",0.9996],
        PARAMETER[""false_easting"",500000],
        PARAMETER[""false_northing"",0],
        AUTHORITY[""EPSG"",""32645""],
        AXIS[""Easting"",EAST],
        AXIS[""Northing"",NORTH]]";

        }
    }
}
