using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace Draw
{
    /// <summary>
    /// Класът шестоъгълник е основен примитив, който е наследник на базовия Shape.
    /// </summary>
    public class HexagonShape : Shape
    {
        #region Constructor

        public HexagonShape(RectangleF rect) : base(rect)
        {
        }

        public HexagonShape(HexagonShape hexagon) : base(hexagon)
        {
        }

        #endregion

        /// <summary>
        /// Проверка за принадлежност на точка point към шестоъгълника.
        /// </summary>
        public override bool Contains(PointF point)
        {
            if (base.Contains(point))
            {
                PointF[] hexagonPoints = GetHexagonPoints();
                using (GraphicsPath path = new GraphicsPath())
                {
                    path.AddPolygon(hexagonPoints);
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
            PointF[] hexagonPoints = GetHexagonPoints();

            Color fillColor = Color.FromArgb(Opacity, FillColor);
            Color borderColor = Color.FromArgb(Opacity, BorderColor);

            using (SolidBrush brush = new SolidBrush(fillColor))
            {
                grfx.FillPolygon(brush, hexagonPoints);
            }

            using (Pen pen = new Pen(borderColor, BorderWidth))
            {
                grfx.DrawPolygon(pen, hexagonPoints);
            }
        }

        private PointF[] GetHexagonPoints()
        {
            PointF[] points = new PointF[6];
            float centerX = Rectangle.X + Rectangle.Width / 2;
            float centerY = Rectangle.Y + Rectangle.Height / 2;
            float radius = Math.Min(Rectangle.Width, Rectangle.Height) / 2;

            for (int i = 0; i < 6; i++)
            {
                float angle = (float)(Math.PI / 3 * i);
                points[i] = new PointF(
                    centerX + radius * (float)Math.Cos(angle),
                    centerY + radius * (float)Math.Sin(angle)
                );
            }
            return points;
        }
    }
}
