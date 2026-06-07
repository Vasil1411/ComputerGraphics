using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace Draw
{
    /// <summary>
    /// Класът полигон е основен примитив, който е наследник на базовия Shape.
    /// </summary>
    public class PolygonShape : Shape
    {
        #region Constructor

        public PolygonShape(RectangleF rect) : base(rect)
        {
        }

        public PolygonShape(PolygonShape polygon) : base(polygon)
        {
        }

        #endregion

        /// <summary>
        /// Проверка за принадлежност на точка point към полигона.
        /// </summary>
        public override bool Contains(PointF point)
        {
            if (base.Contains(point))
            {
                // For simplicity, we'll create a triangular polygon
                PointF[] polygonPoints = GetPolygonPoints();
                using (GraphicsPath path = new GraphicsPath())
                {
                    path.AddPolygon(polygonPoints);
                    return path.IsVisible(point);
                }
            }
            return false;
        }

        /// <summary>
        /// Частта, визуализираща конкретния примитив.
        /// </summary>
        public override void DrawSelf(Graphics grfx)
        {
            PointF[] polygonPoints = GetPolygonPoints();

            Color fillColor = Color.FromArgb(Opacity, FillColor);
            Color borderColor = Color.FromArgb(Opacity, BorderColor);

            using (SolidBrush brush = new SolidBrush(fillColor))
            {
                grfx.FillPolygon(brush, polygonPoints);
            }

            using (Pen pen = new Pen(borderColor, BorderWidth))
            {
                grfx.DrawPolygon(pen, polygonPoints);
            }
        }

        private PointF[] GetPolygonPoints()
        {
            // Create a simple triangular polygon based on the bounding rectangle
            return new PointF[]
            {
                new PointF(Rectangle.X + Rectangle.Width / 2, Rectangle.Y),
                new PointF(Rectangle.X, Rectangle.Y + Rectangle.Height),
                new PointF(Rectangle.X + Rectangle.Width, Rectangle.Y + Rectangle.Height)
            };
        }
    }
}
