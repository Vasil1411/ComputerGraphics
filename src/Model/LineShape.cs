using System;
using System.Drawing;

namespace Draw
{
    /// <summary>
    /// Класът отсечка е основен примитив, който е наследник на базовия Shape.
    /// </summary>
    public class LineShape : Shape
    {
        #region Constructor

        public LineShape(RectangleF rect) : base(rect)
        {
        }

        public LineShape(LineShape line) : base(line)
        {
        }

        #endregion

        /// <summary>
        /// Проверка за принадлежност на точка point към отсечката.
        /// </summary>
        public override bool Contains(PointF point)
        {
            if (base.Contains(point))
            {
                // This is a simplified contains check. 
                // A more accurate check would involve checking the distance from the point to the line segment.
                // For this example, we can consider a small area around the line.
                PointF startPoint = new PointF(Rectangle.X, Rectangle.Y);
                PointF endPoint = new PointF(Rectangle.X + Rectangle.Width, Rectangle.Y + Rectangle.Height);

                float dx = endPoint.X - startPoint.X;
                float dy = endPoint.Y - startPoint.Y;
                float length = (float)Math.Sqrt(dx * dx + dy * dy);
                if (length == 0) return false;

                float distance = Math.Abs((point.X - startPoint.X) * dy - (point.Y - startPoint.Y) * dx) / length;

                return distance < 5; // 5 pixels tolerance
            }
            return false;
        }

        /// <summary>
        /// Частта, визуализираща конкретния примитив.
        /// </summary>
        public override void DrawSelf(Graphics grfx)
        {
            Color borderColor = Color.FromArgb(Opacity, BorderColor);

            PointF startPoint = new PointF(Rectangle.X, Rectangle.Y);
            PointF endPoint = new PointF(Rectangle.X + Rectangle.Width, Rectangle.Y + Rectangle.Height);

            using (Pen pen = new Pen(borderColor, BorderWidth))
            {
                grfx.DrawLine(pen, startPoint, endPoint);
            }
        }
    }
}
