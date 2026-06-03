using GMap.NET;
using GMap.NET.WindowsForms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dlrs33Wpfc02General.MapInfo
{
    public class GMapMarkerWithText : GMapMarker
    {
        internal string text;
        public MyPolygon PolygonReference { get; set; }
        public string MarkerText { get; set; }
        public Font TextFont { get; set; }
        public Color TextColor { get; set; }
        public GMapMarkerWithText(PointLatLng point, string text, Font font) : base(point)
        {
            MarkerText = text;
            TextFont = font;
        }
        public override void OnRender(Graphics g)
        {
            // Render the marker
            base.OnRender(g);
            // Render the text on the marker
            if (!string.IsNullOrEmpty(MarkerText) && TextFont != null)
            {
                var textBrush = new SolidBrush(TextColor); // Change color as needed
                var textSize = g.MeasureString(MarkerText, TextFont);
                var textPosition = new PointF(LocalPosition.X - textSize.Width / 2, LocalPosition.Y - textSize.Height / 2);
                g.DrawString(MarkerText, TextFont, textBrush, textPosition);
            }
        }
    }
}
