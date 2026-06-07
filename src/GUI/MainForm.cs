using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Draw
{
	/// <summary>
	/// Върху главната форма е поставен потребителски контрол,
	/// в който се осъществява визуализацията
	/// </summary>
	public partial class MainForm : Form
	{
		/// <summary>
		/// Агрегирания диалогов процесор във формата улеснява манипулацията на модела.
		/// </summary>
		private DialogProcessor dialogProcessor = new DialogProcessor();
		
		public MainForm()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}

		/// <summary>
		/// Изход от програмата. Затваря главната форма, а с това и програмата.
		/// </summary>
		void ExitToolStripMenuItemClick(object sender, EventArgs e)
		{
			Close();
		}
		
		/// <summary>
		/// Събитието, което се прихваща, за да се превизуализира при изменение на модела.
		/// </summary>
		void ViewPortPaint(object sender, PaintEventArgs e)
		{
			dialogProcessor.ReDraw(sender, e);
		}
		
		/// <summary>
		/// Бутон, който поставя на произволно място правоъгълник със зададените размери.
		/// Променя се лентата със състоянието и се инвалидира контрола, в който визуализираме.
		/// </summary>
		void DrawRectangleSpeedButtonClick(object sender, EventArgs e)
		{
			dialogProcessor.AddRandomRectangle();
			
			statusBar.Items[0].Text = "Последно действие: Рисуване на правоъгълник";

			viewPort.Invalidate();
		}

		void DrawEllipseSpeedButtonClick(object sender, EventArgs e)
		{
			dialogProcessor.AddRandomEllipse();

			statusBar.Items[0].Text = "Последно действие: Рисуване на елипса";

			viewPort.Invalidate();
		}

        void DrawPointSpeedButtonClick(object sender, EventArgs e)
        {
            dialogProcessor.AddRandomPoint();
            statusBar.Items[0].Text = "Последно действие: Рисуване на точка";
            viewPort.Invalidate();
        }

        void DrawLineSpeedButtonClick(object sender, EventArgs e)
        {
            dialogProcessor.AddRandomLine();
            statusBar.Items[0].Text = "Последно действие: Рисуване на отсечка";
            viewPort.Invalidate();
        }

		void DrawPolygonSpeedButtonClick(object sender, EventArgs e)
		{
			dialogProcessor.AddRandomPolygon();
			statusBar.Items[0].Text = "Последно действие: Рисуване на полигон";
			viewPort.Invalidate();
		}

		void DrawHexagonSpeedButtonClick(object sender, EventArgs e)
		{
			dialogProcessor.AddRandomHexagon();
			statusBar.Items[0].Text = "Последно действие: Рисуване на шестоъгълник";
			viewPort.Invalidate();
		}

		void RotateButtonClick(object sender, EventArgs e)
		{
			dialogProcessor.RotateSelected();
			statusBar.Items[0].Text = "Последно действие: Завъртане на елемент";
			viewPort.Invalidate();
		}

		void ScaleUpButtonClick(object sender, EventArgs e)
		{
			dialogProcessor.ScaleSelected(1.1f, 1.1f);
			statusBar.Items[0].Text = "Последно действие: Увеличаване на мащаб";
			viewPort.Invalidate();
		}

		void ScaleDownButtonClick(object sender, EventArgs e)
		{
			dialogProcessor.ScaleSelected(0.9f, 0.9f);
			statusBar.Items[0].Text = "Последно действие: Намаляване на мащаб";
			viewPort.Invalidate();
		}

		void GroupButtonClick(object sender, EventArgs e)
		{
			dialogProcessor.GroupSelection();
			statusBar.Items[0].Text = "Последно действие: Групиране на елементи";
			viewPort.Invalidate();
		}

		void UngroupButtonClick(object sender, EventArgs e)
		{
			dialogProcessor.UngroupSelection();
			statusBar.Items[0].Text = "Последно действие: Разгрупиране на елементи";
			viewPort.Invalidate();
		}

		private void ChangeFillColorToolStripMenuItem_Click(object sender, EventArgs e)
		{
			if (dialogProcessor.Selection.Count > 0)
			{
				if (colorDialog1.ShowDialog() == DialogResult.OK)
				{
					foreach (var item in dialogProcessor.Selection)
					{
						item.FillColor = colorDialog1.Color;
					}
					statusBar.Items[0].Text = "Последно действие: Промяна на цвят на запълване";
					viewPort.Invalidate();
				}
			}
		}

		private void ChangeBorderColorToolStripMenuItem_Click(object sender, EventArgs e)
		{
			if (dialogProcessor.Selection.Count > 0)
			{
				if (colorDialog1.ShowDialog() == DialogResult.OK)
				{
					foreach (var item in dialogProcessor.Selection)
					{
						item.BorderColor = colorDialog1.Color;
					}
					statusBar.Items[0].Text = "Последно действие: Промяна на цвят на контура";
					viewPort.Invalidate();
				}
			}
		}

		private void ChangeBorderWidthToolStripMenuItem_Click(object sender, EventArgs e)
		{
			if (dialogProcessor.Selection.Count > 0)
			{
				string value = dialogProcessor.Selection[0].BorderWidth.ToString();
				if (InputDialog.Show("Border Width", "Enter border width:", ref value) == DialogResult.OK)
				{
					if (float.TryParse(value, out float width))
					{
						foreach (var item in dialogProcessor.Selection)
						{
							item.BorderWidth = width;
						}
						statusBar.Items[0].Text = "Последно действие: Промяна на дебелина на контура";
						viewPort.Invalidate();
					}
				}
			}
		}

		private void ChangeOpacityToolStripMenuItem_Click(object sender, EventArgs e)
		{
			if (dialogProcessor.Selection.Count > 0)
			{
				string value = dialogProcessor.Selection[0].Opacity.ToString();
				if (InputDialog.Show("Opacity", "Enter opacity (0-255):", ref value) == DialogResult.OK)
				{
					if (int.TryParse(value, out int opacity) && opacity >= 0 && opacity <= 255)
					{
						foreach (var item in dialogProcessor.Selection)
						{
							item.Opacity = opacity;
						}
						statusBar.Items[0].Text = "Последно действие: Промяна на прозрачност";
						viewPort.Invalidate();
					}
				}
			}
		}

		/// <summary>
		/// Прихващане на координатите при натискането на бутон на мишката и проверка (в обратен ред) дали не е
		/// щракнато върху елемент. Ако е така то той се отбелязва като селектиран и започва процес на "влачене".
		/// Промяна на статуса и инвалидиране на контрола, в който визуализираме.
		/// Реализацията се диалогът с потребителя, при който се избира "най-горния" елемент от екрана.
		/// </summary>
		void ViewPortMouseDown(object sender, System.Windows.Forms.MouseEventArgs e)
		{
			if (pickUpSpeedButton.Checked) {
                Shape clickedShape = dialogProcessor.SelectShapeAt(e.Location);
                bool isCtrlPressed = ModifierKeys == Keys.Control;

                if (!isCtrlPressed)
                {
                    // If not holding Ctrl, and either clicking on nothing or a new shape, clear the old selection.
                    if (clickedShape == null || !dialogProcessor.Selection.Contains(clickedShape))
                    {
                        dialogProcessor.Selection.Clear();
                    }
                }

                if (clickedShape != null)
                {
                    if (isCtrlPressed)
                    {
                        // Add or remove from selection with Ctrl
                        if (dialogProcessor.Selection.Contains(clickedShape))
                        {
                            dialogProcessor.Selection.Remove(clickedShape);
                        }
                        else
                        {
                            dialogProcessor.Selection.Add(clickedShape);
                        }
                    }
                    else
                    {
                        // If not holding Ctrl, and the shape is not already selected, select it.
                        if (!dialogProcessor.Selection.Contains(clickedShape))
                        {
                            dialogProcessor.Selection.Add(clickedShape);
                        }
                    }

                    dialogProcessor.IsDragging = true;
                    dialogProcessor.LastLocation = e.Location;
                    statusBar.Items[0].Text = "Последно действие: Селекция на примитив(и)";
                }
                else
                {
                    // Clicked on empty space without Ctrl
                    if (!isCtrlPressed)
                    {
                        dialogProcessor.Selection.Clear();
                    }
                }
				
				viewPort.Invalidate();
			}
		}

		/// <summary>
		/// Прихващане на преместването на мишката.
		/// Ако сме в режм на "влачене", то избрания елемент се транслира.
		/// </summary>
		void ViewPortMouseMove(object sender, System.Windows.Forms.MouseEventArgs e)
		{
			if (dialogProcessor.IsDragging) {
				if (dialogProcessor.Selection != null) statusBar.Items[0].Text = "Последно действие: Влачене";
				dialogProcessor.TranslateTo(e.Location);
				viewPort.Invalidate();
			}
		}

		/// <summary>
		/// Прихващане на отпускането на бутона на мишката.
		/// Излизаме от режим "влачене".
		/// </summary>
		void ViewPortMouseUp(object sender, System.Windows.Forms.MouseEventArgs e)
		{
			dialogProcessor.IsDragging = false;
		}
	}
}
