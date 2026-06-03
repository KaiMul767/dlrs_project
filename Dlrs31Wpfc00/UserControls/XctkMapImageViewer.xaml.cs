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

using System.ComponentModel;

namespace Dlrs31Wpfc00.UserControls
{
    /// <summary>
    /// Interaction logic for XctkMapImageViewer.xaml
    /// </summary>
    public partial class XctkMapImageViewer : System.Windows.Controls.UserControl
    {
        private System.Windows.Point? lastCenterPositionOnTarget;
        private System.Windows.Point? lastMousePositionOnTarget;
        private System.Windows.Point? lastDragPoint;
        private bool FrmInitialized = false;
        public XctkMapImageViewer()
        {
            InitializeComponent();
        }

        private void UserControl_Initialized(object sender, EventArgs e)
        {
            if (DesignerProperties.GetIsInDesignMode(this))
                return;


            ////if (!this.FrmInitialized)
            ////{
            ////    this.FrmInitialized = true;
            ////    this.scrollViewer1.ScrollChanged += this.OnScrollViewerScrollChanged;
            ////    this.scrollViewer1.MouseLeftButtonUp += this.OnMouseLeftButtonUp;
            ////    this.scrollViewer1.PreviewMouseLeftButtonUp += this.OnMouseLeftButtonUp;
            ////    this.scrollViewer1.PreviewMouseWheel += this.OnPreviewMouseWheel;
            ////    this.scrollViewer1.PreviewMouseLeftButtonDown += this.OnMouseLeftButtonDown;
            ////    this.scrollViewer1.MouseMove += OnMouseMove;
            ////    this.slider1.ValueChanged += this.OnSliderValueChanged;
            ////    //OpenFileDialog op = new OpenFileDialog();
            ////    //op.Title = "Select a picture";
            ////    //op.Filter = "All supported graphics|*.jpg;*.jpeg;*.png|" +
            ////    //  "JPEG (*.jpg;*.jpeg)|*.jpg;*.jpeg|" +
            ////    //  "Portable Network Graphic (*.png)|*.png";

            ////}
        }
        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {

            if (DesignerProperties.GetIsInDesignMode(this))
                return;

            if (!this.FrmInitialized)
            {
                this.FrmInitialized = true;
                this.scrollViewer1.ScrollChanged += this.OnScrollViewerScrollChanged;
                this.scrollViewer1.MouseLeftButtonUp += this.OnMouseLeftButtonUp;
                this.scrollViewer1.PreviewMouseLeftButtonUp += this.OnMouseLeftButtonUp;
                this.scrollViewer1.PreviewMouseWheel += this.OnPreviewMouseWheel;
                this.scrollViewer1.PreviewMouseLeftButtonDown += this.OnMouseLeftButtonDown;
                this.scrollViewer1.MouseMove += OnMouseMove;
                this.slider1.ValueChanged += this.OnSliderValueChanged;
                //OpenFileDialog op = new OpenFileDialog();
                //op.Title = "Select a picture";
                //op.Filter = "All supported graphics|*.jpg;*.jpeg;*.png|" +
                //  "JPEG (*.jpg;*.jpeg)|*.jpg;*.jpeg|" +
                //  "Portable Network Graphic (*.png)|*.png";

            }

        }
        void OnMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            this.scrollViewer1.Cursor = System.Windows.Input.Cursors.Arrow;
            this.scrollViewer1.ReleaseMouseCapture();
            this.lastDragPoint = null;
        }
        //Zoom
        void OnMouseMove(object sender, System.Windows.Input.MouseEventArgs e)
        {


            if (this.lastDragPoint.HasValue)
            {
                System.Windows.Point posNow = e.GetPosition(this.scrollViewer1);

                double dX = posNow.X - this.lastDragPoint.Value.X;
                double dY = posNow.Y - this.lastDragPoint.Value.Y;

                this.lastDragPoint = posNow;

                this.scrollViewer1.ScrollToHorizontalOffset(this.scrollViewer1.HorizontalOffset - dX);
                this.scrollViewer1.ScrollToVerticalOffset(this.scrollViewer1.VerticalOffset - dY);
            }
        }
        void OnMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            var mousePos = e.GetPosition(this.scrollViewer1);
            if (mousePos.X <= this.scrollViewer1.ViewportWidth && mousePos.Y < this.scrollViewer1.ViewportHeight) //make sure we still can use the scrollbars
            {
                this.scrollViewer1.Cursor = System.Windows.Input.Cursors.SizeAll;// .Hand;
                this.lastDragPoint = mousePos;
                Mouse.Capture(this.scrollViewer1);
            }
        }
        void OnPreviewMouseWheel(object sender, MouseWheelEventArgs e)
        {
            this.lastMousePositionOnTarget = Mouse.GetPosition(this.grid1);

            if (e.Delta > 0)
            {
                this.slider1.Value += 0.25;
            }
            if (e.Delta < 0)
            {
                this.slider1.Value -= 0.25;
            }

            e.Handled = true;
        }
        private void btnZoom_Click(object sender, RoutedEventArgs e)
        {
            string btn1 = ((System.Windows.Controls.Button)sender).Name.ToString();
            switch (btn1)
            {
                case "btnZDown":
                    this.slider1.Value -= 0.25;
                    break;
                case "btnZUp":
                    this.slider1.Value += 0.25;
                    break;
                case "btnZReset":
                    this.slider1.Value = 1;
                    break;

            }
        }
        void OnSliderValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            scaleTransform.ScaleX = e.NewValue;
            scaleTransform.ScaleY = e.NewValue;
            this.slider1.ToolTip = (this.slider1.Value * 100).ToString("###0.00") + "%";
            var centerOfViewport = new System.Windows.Point(this.scrollViewer1.ViewportWidth / 2, this.scrollViewer1.ViewportHeight / 2);
            this.lastCenterPositionOnTarget = this.scrollViewer1.TranslatePoint(centerOfViewport, this.grid1);
        }
        void OnScrollViewerScrollChanged(object sender, ScrollChangedEventArgs e)
        {
            if (e.ExtentHeightChange != 0 || e.ExtentWidthChange != 0)
            {
                System.Windows.Point? targetBefore = null;
                System.Windows.Point? targetNow = null;

                if (!lastMousePositionOnTarget.HasValue)
                {
                    if (lastCenterPositionOnTarget.HasValue)
                    {
                        var centerOfViewport = new System.Windows.Point(this.scrollViewer1.ViewportWidth / 2, this.scrollViewer1.ViewportHeight / 2);
                        System.Windows.Point centerOfTargetNow = this.scrollViewer1.TranslatePoint(centerOfViewport, this.grid1);

                        targetBefore = lastCenterPositionOnTarget;
                        targetNow = centerOfTargetNow;
                    }
                }
                else
                {
                    targetBefore = lastMousePositionOnTarget;
                    targetNow = Mouse.GetPosition(this.grid1);

                    lastMousePositionOnTarget = null;
                }

                if (targetBefore.HasValue)
                {
                    double dXInTargetPixels = targetNow.Value.X - targetBefore.Value.X;
                    double dYInTargetPixels = targetNow.Value.Y - targetBefore.Value.Y;

                    double multiplicatorX = e.ExtentWidth / this.grid1.Width;
                    double multiplicatorY = e.ExtentHeight / this.grid1.Height;

                    double newOffsetX = this.scrollViewer1.HorizontalOffset - dXInTargetPixels * multiplicatorX;
                    double newOffsetY = this.scrollViewer1.VerticalOffset - dYInTargetPixels * multiplicatorY;

                    if (double.IsNaN(newOffsetX) || double.IsNaN(newOffsetY))
                    {
                        return;
                    }

                    this.scrollViewer1.ScrollToHorizontalOffset(newOffsetX);
                    this.scrollViewer1.ScrollToVerticalOffset(newOffsetY);
                }
            }
        }
        private void chkEnableMagnifier_Click(object sender, RoutedEventArgs e)
        {
            this.MagnifiyingGlass.Visibility = (this.chkEnableMagnifier.IsChecked == true ?
                Visibility.Visible : Visibility.Collapsed);

        }
        private void ZoomFactorDropDown_ValueChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
        {
            MagnifiyingGlass.ZoomFactor = (1.0 - (double)this.ZoomFactorDropDown.Value);
        }
        private void RadiusDropDown_ValueChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
        {
            MagnifiyingGlass.Radius = (double)RadiusDropDown.Value;
        }

    }
}
