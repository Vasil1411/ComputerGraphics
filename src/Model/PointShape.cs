using System;
using System.Drawing;

namespace Draw
{
    /// <summary>
    /// Класът точка е основен примитив, който е наследник на базовия Shape.
    /// </summary>
    public class PointShape : Shape
    {
        #region Constructor

        public PointShape(RectangleF rect) : base(rect)
        {
        }

        public PointShape(PointShape point) : base(point)
        {
        }

        #endregion

        /// <summary>
        /// Проверка за принадлежност на точка point към точката.
        /// </summary>
        public override bool Contains(PointF point)
        {
            // A point is represented by a small rectangle, so we can use the base implementation.
            return base.Contains(point);
        }

        /// <summary>
        /// Частта, визуализираща конкретния примитив.
        /// </summary>
        public override void DrawSelf(Graphics grfx)
        {
            Color fillColor = Color.FromArgb(Opacity, FillColor);
            Color borderColor = Color.FromArgb(Opacity, BorderColor);

            // A point is drawn as a small filled rectangle.
            using (SolidBrush brush = new SolidBrush(fillColor))
            {
                grfx.FillRectangle(brush, Rectangle.X, Rectangle.Y, 5, 5);
            }
            using (Pen pen = new Pen(borderColor, BorderWidth))
            {
                grfx.DrawRectangle(pen, Rectangle.X, Rectangle.Y, 5, 5);
            }
        }
    }
}
