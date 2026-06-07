using System;
using System.Drawing;

namespace Draw
{
    /// <summary>
    /// Класът елипса е основен примитив, който е наследник на базовия Shape.
    /// </summary>
    public class EllipseShape : Shape
    {
        #region Constructor

        public EllipseShape(RectangleF rect) : base(rect)
        {
        }

        public EllipseShape(EllipseShape ellipse) : base(ellipse)
        {
        }

        #endregion

        /// <summary>
        /// Проверка за принадлежност на точка point към елипсата.
        /// </summary>
        public override bool Contains(PointF point)
        {
            if (base.Contains(point))
            {
                // Center of the ellipse
                float centerX = Rectangle.X + Rectangle.Width / 2;
                float centerY = Rectangle.Y + Rectangle.Height / 2;

                // Radii of the ellipse
                float radiusX = Rectangle.Width / 2;
                float radiusY = Rectangle.Height / 2;

                if (radiusX <= 0 || radiusY <= 0)
                    return false;

                // Check if the point is inside the ellipse using the ellipse equation
                // (x - h)^2 / a^2 + (y - k)^2 / b^2 <= 1
                float dx = point.X - centerX;
                float dy = point.Y - centerY;

                return (dx * dx) / (radiusX * radiusX) + (dy * dy) / (radiusY * radiusY) <= 1;
            }
            else
                return false;
        }

        /// <summary>
        /// Частта, визуализираща конкретния примитив.
        /// </summary>
        public override void DrawSelf(Graphics grfx)
        {
            Color fillColor = Color.FromArgb(Opacity, FillColor);
            Color borderColor = Color.FromArgb(Opacity, BorderColor);

            using (SolidBrush brush = new SolidBrush(fillColor))
            {
                grfx.FillEllipse(brush, Rectangle);
            }

            using (Pen pen = new Pen(borderColor, BorderWidth))
            {
                grfx.DrawEllipse(pen, Rectangle);
            }
        }
    }
}
