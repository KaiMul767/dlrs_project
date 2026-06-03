using GMap.NET;
using GMap.NET.WindowsForms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dlrs33Wpfc02General.MapInfo
{
    public class MyPolygon : GMapPolygon
    {

        public string DagNo { get; set; }
        public GMapMarkerWithText AssociatedLabel { get; set; }
        public MyPolygon(List<PointLatLng> points, string name) : base(points, name)
        {

        }
        public event Action OnPolygonEnter;
        public event Action OnPolygonLeave;

        public void HandleMouseEnter()
        {
            OnPolygonEnter?.Invoke();
        }

        public void HandleMouseLeave()
        {
            OnPolygonLeave?.Invoke();
        }
    }
}
