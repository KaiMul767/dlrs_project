

namespace Dlrs33Wpfc02General.MapInfo
{
    partial class JsonViwerWindow
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);

            this.gMapControl1 = new GMap.NET.WindowsForms.GMapControl();
            this.SuspendLayout();
            this.gMapControl1.Bearing = 0F;
            this.gMapControl1.CanDragMap = true;
            this.gMapControl1.EmptyTileColor = System.Drawing.Color.Navy;
            this.gMapControl1.GrayScaleMode = false;
            this.gMapControl1.HelperLineOption = GMap.NET.WindowsForms.HelperLineOptions.DontShow;
            this.gMapControl1.LevelsKeepInMemory = 5;
            // this.gMapControl1.Location = new System.Drawing.Point(-10, 6);
            this.gMapControl1.MarkersEnabled = true;
            this.gMapControl1.MaxZoom = 2;
            this.gMapControl1.MinZoom = 2;
            this.gMapControl1.MouseWheelZoomEnabled = true;
            this.gMapControl1.MouseWheelZoomType = GMap.NET.MouseWheelZoomType.MousePositionAndCenter;
            this.gMapControl1.Name = "gMapControl1";
            this.gMapControl1.NegativeMode = false;
            this.gMapControl1.PolygonsEnabled = true;
            this.gMapControl1.RetryLoadTile = 0;
            this.gMapControl1.RoutesEnabled = true;
            this.gMapControl1.ScaleMode = GMap.NET.WindowsForms.ScaleModes.Integer;
            this.gMapControl1.SelectedAreaFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(65)))), ((int)(((byte)(105)))), ((int)(((byte)(225)))));
            this.gMapControl1.ShowTileGridLines = false;
            this.gMapControl1.Size = new System.Drawing.Size(900, 430);
            this.gMapControl1.TabIndex = 2;
            this.gMapControl1.Zoom = 0D;
            this.gMapControl1.Padding = new Padding(5, 5, 5, 5);


            Button switchToSatelliteButton = new Button
            {
                Text = "স্যাটেলাইট",
                Location = new System.Drawing.Point(10, 5),
                Width = 60,
                Height = 15,
                Cursor = Cursors.Hand,
                ForeColor = System.Drawing.Color.Maroon,
                BackColor = System.Drawing.Color.LightBlue,
                FlatStyle = FlatStyle.Flat


            };
            switchToSatelliteButton.MouseEnter += (sender, e) => { switchToSatelliteButton.BackColor = System.Drawing.Color.White; };
            switchToSatelliteButton.MouseLeave += (sender, e) => {
                switchToSatelliteButton.BackColor = System.Drawing.Color.LightBlue;

            };


            Button switchToNormalButton = new Button
            {
                Text = "গুগল",
                Location = new System.Drawing.Point(80, 5),
                Width = 60,
                Height = 15,
                Cursor = Cursors.Hand,
                ForeColor = System.Drawing.Color.Maroon,
                BackColor = System.Drawing.Color.LightBlue,
                FlatStyle = FlatStyle.Flat


            };

            switchToNormalButton.MouseEnter += (sender, e) => { switchToNormalButton.BackColor = System.Drawing.Color.White; };
            switchToNormalButton.MouseLeave += (sender, e) => { switchToNormalButton.BackColor = System.Drawing.Color.LightBlue; };

            Button openmap = new Button
            {
                Text = "ওপেনস্ট্রীট",
                Location = new System.Drawing.Point(150, 5),
                Width = 60,
                Height = 15,
                Cursor = Cursors.Hand,
                ForeColor = System.Drawing.Color.Maroon,
                BackColor = System.Drawing.Color.LightBlue,
                FlatStyle = FlatStyle.Flat

            };

            openmap.MouseEnter += (sender, e) => { openmap.BackColor = System.Drawing.Color.White; };
            openmap.MouseLeave += (sender, e) => { openmap.BackColor = System.Drawing.Color.LightBlue; };
            this.Controls.Add(openmap);
            //openmap.MouseEnter += (sender, e) => { openmap.BackColor = System.Drawing.Color.White; };
            //openmap.MouseLeave += (sender, e) => { openmap.BackColor = System.Drawing.Color.LightBlue; };
            //this.Controls.Add(openmap);
            //openmap.Click += Openmap_Click;
            this.Controls.Add(switchToNormalButton);
            switchToSatelliteButton.Click += SwitchToSatelliteButton_Click;
            switchToNormalButton.Click += SwitchToNormalButton_Click;
            //switchToYahooButton.Click += SwitchToYahooButton_Click;
            this.Controls.Add(switchToSatelliteButton);
            // this.Controls.Add(switchToYahooButton);
            openmap.Click += Openmap_Click;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.gMapControl1);
            this.Name = "MyuserControl";
            this.Size = new System.Drawing.Size(900, 430);
            this.ResumeLayout(false);

        }

        #endregion
        public GMap.NET.WindowsForms.GMapControl gMapControl1;
    }
}
