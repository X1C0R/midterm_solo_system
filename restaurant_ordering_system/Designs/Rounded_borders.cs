using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing.Drawing2D;


namespace restaurant_ordering_system
{
    public static class Rounded_borders
    {
        //Table border with rounded corners
        public static void TableBorder(Control control, int radius)
        {
            void Apply()
            {
                if (control.Width <= 0 || control.Height <= 0) return;

                int rad = Math.Min(radius, Math.Min(control.Width, control.Height) / 2);

                GraphicsPath path = new GraphicsPath();

                path.AddArc(0, 0, rad, rad, 180, 90);
                path.AddArc(control.Width - rad, 0, rad, rad, 270, 90);
                path.AddArc(control.Width - rad, control.Height - rad, rad, rad, 0, 90);
                path.AddArc(0, control.Height - rad, rad, rad, 90, 90);

                path.CloseFigure();
                control.Region = new Region(path);
            }

            // prevent stacking events
            control.Resize -= Control_Resize;
            control.Resize += Control_Resize;

            void Control_Resize(object sender, EventArgs e)
            {
                Apply();
            }

            Apply();
        }

        //Form border with rounded corners
        public static void FormBorder(Form form, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int width = form.Width;
            int height = form.Height;
            int r = radius;

            path.StartFigure();
            path.AddArc(0, 0, r, r, 180, 91);                   //Top left
            path.AddArc(width - r, 0, r, r, 270, 90);           //Top right
            path.AddArc(width - r, height - r, r, r, 0, 90);    //Bottom right
            path.AddArc(0, height - r, r, r, 90, 90);           //Bottom left
            path.CloseFigure();

            form.Region = new Region(path);

        }

        public static void ButtonBorder(Control control, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            path.StartFigure();
            path.AddArc(new Rectangle(0, 0, radius, radius), 180, 90);
            path.AddArc(new Rectangle(control.Width - radius, 0, radius, radius), 270, 90);
            path.AddArc(new Rectangle(control.Width - radius, control.Height - radius, radius, radius), 0, 90);
            path.AddArc(new Rectangle(0, control.Height - radius, radius, radius), 90, 90);
            path.CloseFigure();

            control.Region = new Region(path);
            
        }

        

    }
    //image with Circle border
    public class PictureBorder : PictureBox
    {
        public int BorderSize { get; set; } = 1;
        public Color BorderColor { get; set; } = Color.Gray;

        public PictureBorder()
        {
            this.SizeMode = PictureBoxSizeMode.Zoom;
            this.Resize +=  (s,e) => SetCircularRegion();
        }

        protected override void OnPaint(PaintEventArgs pe)
        {
            base.OnPaint(pe);
            pe.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            using (Pen pen = new Pen(BorderColor, BorderSize))
            {
                pe.Graphics.DrawEllipse(
                    pen,
                    BorderSize / 2,
                    BorderSize / 2,
                    this.Width - BorderSize,
                    this.Height - BorderSize
                    );
            }

        }

        private void SetCircularRegion()
        {
            GraphicsPath path = new GraphicsPath();
            path.AddEllipse(0, 0, this.Width, this.Height);
            this.Region = new Region(path);
        }
    }
    //panel with Circle border
    public class CirclePanel : Panel
    {
        public int BorderSize { get; set; } = 5;
        public Color BorderColor { get; set; } = Color.Gainsboro;

        protected override void OnPaint(PaintEventArgs pe)
        {
            base.OnPaint(pe);
            pe.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddEllipse(0, 0, this.Width - 1, this.Height -1 );
                this.Region = new Region(path);
            }

            using (Pen pen = new Pen(BorderColor, BorderSize))
            {
                pe.Graphics.DrawEllipse(pen, 1,1 , this.Width - 1, this.Height - 1);
            }
        }
    }

    //Image button with custom layout
    public class CustomButton : Button
    {
        public Image CustomImage { get; set; }

        public int ImageX { get; set; } = 5;
        public int ImageY { get; set; } = 5;
        public int ImageWidth { get; set; } = 5;
        public int ImageHeight { get; set; } = 5;

        protected override void OnPaint(PaintEventArgs pe)
        {
            base.OnPaint(pe);

            if (CustomImage != null)
            {
                pe.Graphics.DrawImage(
                    CustomImage,
                    new Rectangle(ImageX, ImageY, ImageWidth, ImageHeight)
                );
            }
        }
    }

}
