using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Drawing.Drawing2D;

namespace Draw
{
	/// <summary>
	/// Класът, който ще бъде 사용ван при управляване на диалога.
	/// </summary>
	public class DialogProcessor : DisplayProcessor
	{
		#region Constructor
		
		public DialogProcessor()
		{
		}
		
		#endregion

        public override void Draw(Graphics grfx)
        {
            base.Draw(grfx);

            using (Pen selectionPen = new Pen(Color.Red, 1))
            {
                selectionPen.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash;
                foreach (var item in Selection)
                {
                    PointF[] corners = {
                        new PointF(item.Rectangle.Left, item.Rectangle.Top),
                        new PointF(item.Rectangle.Right, item.Rectangle.Top),
                        new PointF(item.Rectangle.Right, item.Rectangle.Bottom),
                        new PointF(item.Rectangle.Left, item.Rectangle.Bottom)
                    };

                    var matrix = item.Matrix.Clone();
                    matrix.TransformPoints(corners);

                    grfx.DrawPolygon(selectionPen, corners);
                }
            }
        }
		
		public override void DrawShape(Graphics grfx, Shape item)
		{
			if (item is GroupShape group)
			{
				var groupState = grfx.Save();
				grfx.MultiplyTransform(group.Matrix, MatrixOrder.Prepend);

				foreach (var subItem in group.SubItems)
				{
					DrawShape(grfx, subItem); // Recursive call
				}

				grfx.Restore(groupState);
			}
			else
			{
				base.DrawShape(grfx, item);
			}
		}

		#region Properties

		/// <summary>
		/// Избрани елементи.
		/// </summary>
		private List<Shape> selection = new List<Shape>();
		public List<Shape> Selection {
			get { return selection; }
			set { selection = value; }
		}
		
		/// <summary>
		/// Дали в момента диалога е в състояние на "влачене" на избрания елемент.
		/// </summary>
		private bool isDragging;
		public bool IsDragging {
			get { return isDragging; }
			set { isDragging = value; }
		}
		
		/// <summary>
		/// Последна позиция на мишката при "влачене".
		/// Използва се за определяне на вектора на транслация.
		/// </summary>
		private PointF lastLocation;
		public PointF LastLocation {
			get { return lastLocation; }
			set { lastLocation = value; }
		}
		
		#endregion
		
		/// <summary>
		/// Добавя примитив - правоъгълник на произволно място върху клиентската област.
		/// </summary>
		public void AddRandomRectangle()
		{
			Random rnd = new Random();
			int x = rnd.Next(100,1000);
			int y = rnd.Next(100,600);
			
			RectangleShape rect = new RectangleShape(new Rectangle(x,y,100,200));
			rect.FillColor = Color.White;

			ShapeList.Add(rect);
		}

        /// <summary>
        /// Добавя примитив - елипса на произволно място върху клиентската област.
        /// </summary>
        public void AddRandomEllipse()
        {
            Random rnd = new Random();
            int x = rnd.Next(100, 1000);
            int y = rnd.Next(100, 600);

            EllipseShape ellipse = new EllipseShape(new Rectangle(x, y, 200, 100));
            ellipse.FillColor = Color.White;

            ShapeList.Add(ellipse);
        }

        /// <summary>
        /// Добавя примитив - точка на произволно място върху клиентската област.
        /// </summary>
        public void AddRandomPoint()
        {
            Random rnd = new Random();
            int x = rnd.Next(100, 1000);
            int y = rnd.Next(100, 600);

            PointShape point = new PointShape(new Rectangle(x, y, 5, 5));
            point.FillColor = Color.White;

            ShapeList.Add(point);
        }

        /// <summary>
        /// Добавя примитив - отсечка на произволно място върху клиентската област.
        /// </summary>
        public void AddRandomLine()
        {
            Random rnd = new Random();
            int x = rnd.Next(100, 1000);
            int y = rnd.Next(100, 600);

            LineShape line = new LineShape(new Rectangle(x, y, 150, 80));
            line.FillColor = Color.White;

            ShapeList.Add(line);
        }

        /// <summary>
        /// Добавя примитив - полигон на произволно място върху клиентската област.
        /// </summary>
        public void AddRandomPolygon()
        {
            Random rnd = new Random();
            int x = rnd.Next(100, 1000);
            int y = rnd.Next(100, 600);

            PolygonShape polygon = new PolygonShape(new Rectangle(x, y, 150, 150));
            polygon.FillColor = Color.White;

            ShapeList.Add(polygon);
        }

        /// <summary>
        /// Добавя примитив - шестоъгълник на произволно място върху клиентската област.
        /// </summary>
        public void AddRandomHexagon()
        {
            Random rnd = new Random();
            int x = rnd.Next(100, 1000);
            int y = rnd.Next(100, 600);

            HexagonShape hexagon = new HexagonShape(new Rectangle(x, y, 150, 150));
            hexagon.FillColor = Color.White;

            ShapeList.Add(hexagon);
        }
		
		/// <summary>
		/// Проверява дали дадена точка е в елемента.
		/// Обхожда в ред обратен на визуализацията с цел намиране на
		/// "най-горния" елемент т.е. този който виждаме под мишката.
		/// </summary>
		/// <param name="point">Указана точка</param>
		/// <returns>Елемента на изображението, на който принадлежи дадената точка.</returns>
		public Shape SelectShapeAt(PointF point)
		{
			for(int i = ShapeList.Count - 1; i >= 0; i--){
                var shape = ShapeList[i];

                var matrix = shape.Matrix.Clone();
                matrix.Invert();

                PointF[] points = { point };
                matrix.TransformPoints(points);
                PointF localPoint = points[0];

				if (shape.Contains(localPoint)){
					return shape;
				}	
			}
			return null;
		}

        public void SelectOrDeselectAt(PointF point)
        {
            Shape shape = SelectShapeAt(point);
            if (shape != null)
            {
                if (Selection.Contains(shape))
                {
                    Selection.Remove(shape);
                }
                else
                {
                    Selection.Add(shape);
                }
            }
        }
		
		/// <summary>
		/// Транслация на избраният елемент на вектора определен от <paramref name="p>p</paramref>
		/// </summary>
		/// <param name="p">Вектор на транслация.</param>
		public void TranslateTo(PointF p)
		{
			if (Selection.Count > 0) {
                float dx = p.X - lastLocation.X;
                float dy = p.Y - lastLocation.Y;
                foreach (var item in Selection)
                {
                    // Modify the matrix for translation for consistency
                    item.Matrix.Translate(dx, dy, System.Drawing.Drawing2D.MatrixOrder.Append);
                }
				lastLocation = p;
			}
		}

        /// <summary>
        /// Завърта избрания елемент на 15 градуса.
        /// </summary>
        public void RotateSelected(float angle = 15)
        {
            if (Selection.Count > 0)
            {
                foreach (var item in Selection)
                {
                    float centerX = item.Location.X + item.Width / 2;
                    float centerY = item.Location.Y + item.Height / 2;
                    item.Matrix.RotateAt(angle, new PointF(centerX, centerY));
                }
            }
        }

        /// <summary>
        /// Мащабира избрания елемент.
        /// </summary>
        public void ScaleSelected(float scaleX, float scaleY)
        {
            if (Selection.Count > 0)
            {
                foreach (var item in Selection)
                {
                    // Scaling relative to the center requires translating to origin, scaling, and translating back.
                    float centerX = item.Location.X + item.Width / 2;
                    float centerY = item.Location.Y + item.Height / 2;

                    item.Matrix.Translate(centerX, centerY, System.Drawing.Drawing2D.MatrixOrder.Append);
                    item.Matrix.Scale(scaleX, scaleY, System.Drawing.Drawing2D.MatrixOrder.Append);
                    item.Matrix.Translate(-centerX, -centerY, System.Drawing.Drawing2D.MatrixOrder.Append);
                }
            }
        }

		public void GroupSelection()
		{
			if (Selection.Count < 2) return;

			// Find the bounding box of the selection to create the group's initial rectangle
			float minX = float.MaxValue;
			float minY = float.MaxValue;
			float maxX = float.MinValue;
			float maxY = float.MinValue;

			foreach (var item in Selection)
			{
				minX = Math.Min(minX, item.Rectangle.Left);
				minY = Math.Min(minY, item.Rectangle.Top);
				maxX = Math.Max(maxX, item.Rectangle.Right);
				maxY = Math.Max(maxY, item.Rectangle.Bottom);
			}
			var groupRect = new RectangleF(minX, minY, maxX - minX, maxY - minY);
			var group = new GroupShape(groupRect);

			group.SubItems.AddRange(Selection);

			// Remove the individual items from the main list
			foreach (var item in Selection)
			{
				ShapeList.Remove(item);
			}

			ShapeList.Add(group);

			// Select the new group
			Selection.Clear();
			Selection.Add(group);
		}

		public void UngroupSelection()
		{
			if (Selection.Count != 1 || !(Selection[0] is GroupShape)) return;

			var group = (GroupShape)Selection[0];
			
			// Apply the group's transformation to each sub-item before ungrouping
            foreach (var item in group.SubItems)
            {
                item.Matrix.Multiply(group.Matrix, System.Drawing.Drawing2D.MatrixOrder.Append);
            }

            // Add the sub-items back to the main list
            ShapeList.AddRange(group.SubItems);

            // Remove the group from the main list
            ShapeList.Remove(group);

            // Select the ungrouped items
            Selection.Clear();
            Selection.AddRange(group.SubItems);
		}
	}
}
