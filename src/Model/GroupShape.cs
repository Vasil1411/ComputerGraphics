using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace Draw
{
    public class GroupShape : Shape
    {
        public List<Shape> SubItems { get; set; }

        public GroupShape(RectangleF rect) : base(rect)
        {
            SubItems = new List<Shape>();
        }

        public override RectangleF Rectangle
        {
            get
            {
                if (SubItems.Count == 0)
                    return base.Rectangle;

                float minX = float.MaxValue;
                float minY = float.MaxValue;
                float maxX = float.MinValue;
                float maxY = float.MinValue;

                foreach (var item in SubItems)
                {
                    // We need to get the transformed bounding box of each sub-item
                    PointF[] corners = {
                        new PointF(item.Rectangle.Left, item.Rectangle.Top),
                        new PointF(item.Rectangle.Right, item.Rectangle.Top),
                        new PointF(item.Rectangle.Right, item.Rectangle.Bottom),
                        new PointF(item.Rectangle.Left, item.Rectangle.Bottom)
                    };
                    item.Matrix.TransformPoints(corners);

                    foreach (var corner in corners)
                    {
                        minX = Math.Min(minX, corner.X);
                        minY = Math.Min(minY, corner.Y);
                        maxX = Math.Max(maxX, corner.X);
                        maxY = Math.Max(maxY, corner.Y);
                    }
                }
                return new RectangleF(minX, minY, maxX - minX, maxY - minY);
            }
            set => base.Rectangle = value;
        }

        public override bool Contains(PointF point)
        {
            foreach (var item in SubItems)
            {
                var matrix = item.Matrix.Clone();
                matrix.Invert();
                PointF[] points = { point };
                matrix.TransformPoints(points);
                PointF localPoint = points[0];

                if (item.Contains(localPoint))
                {
                    return true;
                }
            }
            return false;
        }

        public override void DrawSelf(Graphics grfx)
        {
            // The drawing logic is handled by DialogProcessor.DrawShape to allow for recursion.
        }
    }
}
