namespace Draw
{
    partial class MainForm
    {
        /// <summary>
        /// Designer variable used to keep track of non-visual components.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Disposes resources used by the form.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (components != null)
                {
                    components.Dispose();
                }
            }
            base.Dispose(disposing);
        }

        /// <summary>
        /// This method is required for Windows Forms designer support.
        /// Do not change the method contents inside the source code editor. The Forms designer might
        /// not be able to load this method if it was changed manually.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.mainMenu = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.editToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.imageToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.helpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.aboutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.statusBar = new System.Windows.Forms.StatusStrip();
            this.currentStatusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.speedMenu = new System.Windows.Forms.ToolStrip();
            this.drawRectangleSpeedButton = new System.Windows.Forms.ToolStripButton();
            this.toolStripButton1 = new System.Windows.Forms.ToolStripButton();
            this.drawPointSpeedButton = new System.Windows.Forms.ToolStripButton();
            this.drawLineSpeedButton = new System.Windows.Forms.ToolStripButton();
            this.drawPolygonSpeedButton = new System.Windows.Forms.ToolStripButton();
            this.drawHexagonSpeedButton = new System.Windows.Forms.ToolStripButton();
            this.rotateButton = new System.Windows.Forms.ToolStripButton();
            this.scaleUpButton = new System.Windows.Forms.ToolStripButton();
            this.scaleDownButton = new System.Windows.Forms.ToolStripButton();
            this.groupButton = new System.Windows.Forms.ToolStripButton();
            this.ungroupButton = new System.Windows.Forms.ToolStripButton();
            this.pickUpSpeedButton = new System.Windows.Forms.ToolStripButton();
            this.viewPort = new Draw.DoubleBufferedPanel();
            this.colorDialog1 = new System.Windows.Forms.ColorDialog();
            this.mainMenu.SuspendLayout();
            this.statusBar.SuspendLayout();
            this.speedMenu.SuspendLayout();
            this.SuspendLayout();
            // 
            // mainMenu
            // 
            this.mainMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                                    this.fileToolStripMenuItem,
                                    this.editToolStripMenuItem,
                                    this.imageToolStripMenuItem,
                                    this.helpToolStripMenuItem});
            this.mainMenu.Location = new System.Drawing.Point(0, 0);
            this.mainMenu.Name = "mainMenu";
            this.mainMenu.Size = new System.Drawing.Size(693, 24);
            this.mainMenu.TabIndex = 1;
            this.mainMenu.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                                    this.exitToolStripMenuItem});
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new System.Drawing.Size(35, 20);
            this.fileToolStripMenuItem.Text = "File";
            // 
            // exitToolStripMenuItem
            // 
            this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            this.exitToolStripMenuItem.Size = new System.Drawing.Size(92, 22);
            this.exitToolStripMenuItem.Text = "Exit";
            this.exitToolStripMenuItem.Click += new System.EventHandler(this.ExitToolStripMenuItemClick);
            // 
            // editToolStripMenuItem
            // 
            this.editToolStripMenuItem.Name = "editToolStripMenuItem";
            this.editToolStripMenuItem.Size = new System.Drawing.Size(37, 20);
            this.editToolStripMenuItem.Text = "Edit";
            //
            // Создаване и настройка на подменютата ПРЕДИ да ги добавим в AddRange
            //
            this.changeFillColorToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.changeFillColorToolStripMenuItem.Name = "changeFillColorToolStripMenuItem";
            this.changeFillColorToolStripMenuItem.Size = new System.Drawing.Size(170, 22);
            this.changeFillColorToolStripMenuItem.Text = "Change Fill Color";
            this.changeFillColorToolStripMenuItem.Click += new System.EventHandler(this.ChangeFillColorToolStripMenuItem_Click);
            //
            this.changeBorderColorToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.changeBorderColorToolStripMenuItem.Name = "changeBorderColorToolStripMenuItem";
            this.changeBorderColorToolStripMenuItem.Size = new System.Drawing.Size(170, 22);
            this.changeBorderColorToolStripMenuItem.Text = "Change Border Color";
            this.changeBorderColorToolStripMenuItem.Click += new System.EventHandler(this.ChangeBorderColorToolStripMenuItem_Click);
            //
            this.changeBorderWidthToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.changeBorderWidthToolStripMenuItem.Name = "changeBorderWidthToolStripMenuItem";
            this.changeBorderWidthToolStripMenuItem.Size = new System.Drawing.Size(170, 22);
            this.changeBorderWidthToolStripMenuItem.Text = "Change Border Width";
            this.changeBorderWidthToolStripMenuItem.Click += new System.EventHandler(this.ChangeBorderWidthToolStripMenuItem_Click);
            //
            this.changeOpacityToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.changeOpacityToolStripMenuItem.Name = "changeOpacityToolStripMenuItem";
            this.changeOpacityToolStripMenuItem.Size = new System.Drawing.Size(170, 22);
            this.changeOpacityToolStripMenuItem.Text = "Change Opacity";
            this.changeOpacityToolStripMenuItem.Click += new System.EventHandler(this.ChangeOpacityToolStripMenuItem_Click);
            // 
            // Чак сега ги добавяме към главното меню Edit, след като вече съществуват в паметта
            // 
            this.editToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                                    this.changeFillColorToolStripMenuItem,
                                    this.changeBorderColorToolStripMenuItem,
                                    this.changeBorderWidthToolStripMenuItem,
                                    this.changeOpacityToolStripMenuItem});
            // 
            // imageToolStripMenuItem
            // 
            this.imageToolStripMenuItem.Name = "imageToolStripMenuItem";
            this.imageToolStripMenuItem.Size = new System.Drawing.Size(49, 20);
            this.imageToolStripMenuItem.Text = "Image";
            // 
            // helpToolStripMenuItem
            // 
            this.helpToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                                    this.aboutToolStripMenuItem});
            this.helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            this.helpToolStripMenuItem.Size = new System.Drawing.Size(40, 20);
            this.helpToolStripMenuItem.Text = "Help";
            // 
            // aboutToolStripMenuItem
            // 
            this.aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            this.aboutToolStripMenuItem.Size = new System.Drawing.Size(115, 22);
            this.aboutToolStripMenuItem.Text = "About...";
            // 
            // statusBar
            // 
            this.statusBar.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                                    this.currentStatusLabel});
            this.statusBar.Location = new System.Drawing.Point(0, 401);
            this.statusBar.Name = "statusBar";
            this.statusBar.Size = new System.Drawing.Size(693, 22);
            this.statusBar.TabIndex = 2;
            this.statusBar.Text = "statusStrip1";
            // 
            // currentStatusLabel
            // 
            this.currentStatusLabel.Name = "currentStatusLabel";
            this.currentStatusLabel.Size = new System.Drawing.Size(0, 17);
            // 
            // speedMenu
            // 
            this.speedMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                                    this.drawRectangleSpeedButton,
                                    this.toolStripButton1,
                                    this.drawPointSpeedButton,
                                    this.drawLineSpeedButton,
                                    this.drawPolygonSpeedButton,
                                    this.drawHexagonSpeedButton,
                                    this.rotateButton,
                                    this.scaleUpButton,
                                    this.scaleDownButton,
                                    this.groupButton,
                                    this.ungroupButton,
                                    this.pickUpSpeedButton});
            this.speedMenu.Location = new System.Drawing.Point(0, 24);
            this.speedMenu.Name = "speedMenu";
            this.speedMenu.Size = new System.Drawing.Size(693, 25);
            this.speedMenu.TabIndex = 3;
            this.speedMenu.Text = "toolStrip1";
            // 
            // drawRectangleSpeedButton
            // 
            this.drawRectangleSpeedButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.drawRectangleSpeedButton.Image = ((System.Drawing.Image)(resources.GetObject("drawRectangleSpeedButton.Image")));
            this.drawRectangleSpeedButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.drawRectangleSpeedButton.Name = "drawRectangleSpeedButton";
            this.drawRectangleSpeedButton.Size = new System.Drawing.Size(23, 22);
            this.drawRectangleSpeedButton.Text = "DrawRectangleButton";
            this.drawRectangleSpeedButton.Click += new System.EventHandler(this.DrawRectangleSpeedButtonClick);
            // 
            // toolStripButton1
            // 
            this.toolStripButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripButton1.Image = ((System.Drawing.Image)(resources.GetObject("drawRectangleSpeedButton.Image")));
            this.toolStripButton1.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton1.Name = "toolStripButton1";
            this.toolStripButton1.Size = new System.Drawing.Size(23, 22);
            this.toolStripButton1.Text = "DrawEllipseButton";
            this.toolStripButton1.Click += new System.EventHandler(this.DrawEllipseSpeedButtonClick);
            // 
            // drawPointSpeedButton
            // 
            this.drawPointSpeedButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.drawPointSpeedButton.Image = ((System.Drawing.Image)(resources.GetObject("drawRectangleSpeedButton.Image")));
            this.drawPointSpeedButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.drawPointSpeedButton.Name = "drawPointSpeedButton";
            this.drawPointSpeedButton.Size = new System.Drawing.Size(23, 22);
            this.drawPointSpeedButton.Text = "DrawPointButton";
            this.drawPointSpeedButton.Click += new System.EventHandler(this.DrawPointSpeedButtonClick);
            // 
            // drawLineSpeedButton
            // 
            this.drawLineSpeedButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.drawLineSpeedButton.Image = ((System.Drawing.Image)(resources.GetObject("drawRectangleSpeedButton.Image")));
            this.drawLineSpeedButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.drawLineSpeedButton.Name = "drawLineSpeedButton";
            this.drawLineSpeedButton.Size = new System.Drawing.Size(23, 22);
            this.drawLineSpeedButton.Text = "DrawLineButton";
            this.drawLineSpeedButton.Click += new System.EventHandler(this.DrawLineSpeedButtonClick);
            // 
            // drawPolygonSpeedButton
            // 
            this.drawPolygonSpeedButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.drawPolygonSpeedButton.Image = ((System.Drawing.Image)(resources.GetObject("drawRectangleSpeedButton.Image")));
            this.drawPolygonSpeedButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.drawPolygonSpeedButton.Name = "drawPolygonSpeedButton";
            this.drawPolygonSpeedButton.Size = new System.Drawing.Size(23, 22);
            this.drawPolygonSpeedButton.Text = "DrawPolygonButton";
            this.drawPolygonSpeedButton.Click += new System.EventHandler(this.DrawPolygonSpeedButtonClick);
            // 
            // drawHexagonSpeedButton
            // 
            this.drawHexagonSpeedButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.drawHexagonSpeedButton.Image = ((System.Drawing.Image)(resources.GetObject("drawRectangleSpeedButton.Image")));
            this.drawHexagonSpeedButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.drawHexagonSpeedButton.Name = "drawHexagonSpeedButton";
            this.drawHexagonSpeedButton.Size = new System.Drawing.Size(23, 22);
            this.drawHexagonSpeedButton.Text = "DrawHexagonButton";
            this.drawHexagonSpeedButton.Click += new System.EventHandler(this.DrawHexagonSpeedButtonClick);
            // 
            // rotateButton
            // 
            this.rotateButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.rotateButton.Image = ((System.Drawing.Image)(resources.GetObject("pickUpSpeedButton.Image")));
            this.rotateButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.rotateButton.Name = "rotateButton";
            this.rotateButton.Size = new System.Drawing.Size(23, 22);
            this.rotateButton.Text = "Rotate";
            this.rotateButton.Click += new System.EventHandler(this.RotateButtonClick);
            // 
            // scaleUpButton
            // 
            this.scaleUpButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.scaleUpButton.Name = "scaleUpButton";
            this.scaleUpButton.Size = new System.Drawing.Size(23, 22);
            this.scaleUpButton.Text = "Scale Up";
            this.scaleUpButton.Click += new System.EventHandler(this.ScaleUpButtonClick);
            // 
            // scaleDownButton
            // 
            this.scaleDownButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.scaleDownButton.Name = "scaleDownButton";
            this.scaleDownButton.Size = new System.Drawing.Size(23, 22);
            this.scaleDownButton.Text = "Scale Down";
            this.scaleDownButton.Click += new System.EventHandler(this.ScaleDownButtonClick);
            // 
            // translateButton
            // 
            this.translateButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.translateButton.Name = "translateButton";
            this.translateButton.Size = new System.Drawing.Size(23, 22);
            this.translateButton.Text = "Translate";
            this.translateButton.Click += new System.EventHandler(this.TranslateButtonClick);
            // 
            // groupButton
            // 
            this.groupButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.groupButton.Name = "groupButton";
            this.groupButton.Size = new System.Drawing.Size(23, 22);
            this.groupButton.Text = "Group";
            this.groupButton.Click += new System.EventHandler(this.GroupButtonClick);
            // 
            // ungroupButton
            // 
            this.ungroupButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.ungroupButton.Name = "ungroupButton";
            this.ungroupButton.Size = new System.Drawing.Size(23, 22);
            this.ungroupButton.Text = "Ungroup";
            this.ungroupButton.Click += new System.EventHandler(this.UngroupButtonClick);
            // 
            // pickUpSpeedButton
            // 
            this.pickUpSpeedButton.CheckOnClick = true;
            this.pickUpSpeedButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.pickUpSpeedButton.Image = ((System.Drawing.Image)(resources.GetObject("pickUpSpeedButton.Image")));
            this.pickUpSpeedButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.pickUpSpeedButton.Name = "pickUpSpeedButton";
            this.pickUpSpeedButton.Size = new System.Drawing.Size(23, 22);
            this.pickUpSpeedButton.Text = "toolStripButton1";
            // 
            // viewPort
            // 
            this.viewPort.Dock = System.Windows.Forms.DockStyle.Fill;
            this.viewPort.Location = new System.Drawing.Point(0, 49);
            this.viewPort.Name = "viewPort";
            this.viewPort.Size = new System.Drawing.Size(693, 352);
            this.viewPort.TabIndex = 4;
            this.viewPort.Paint += new System.Windows.Forms.PaintEventHandler(this.ViewPortPaint);
            this.viewPort.MouseMove += new System.Windows.Forms.MouseEventHandler(this.ViewPortMouseMove);
            this.viewPort.MouseDown += new System.Windows.Forms.MouseEventHandler(this.ViewPortMouseDown);
            this.viewPort.MouseUp += new System.Windows.Forms.MouseEventHandler(this.ViewPortMouseUp);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(693, 423);
            this.Controls.Add(this.viewPort);
            this.Controls.Add(this.speedMenu);
            this.Controls.Add(this.statusBar);
            this.Controls.Add(this.mainMenu);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.mainMenu;
            this.Name = "MainForm";
            this.Text = "Draw";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.mainMenu.ResumeLayout(false);
            this.mainMenu.PerformLayout();
            this.statusBar.ResumeLayout(false);
            this.statusBar.PerformLayout();
            this.speedMenu.ResumeLayout(false);
            this.speedMenu.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.ToolStripStatusLabel currentStatusLabel;
        private Draw.DoubleBufferedPanel viewPort;
        private System.Windows.Forms.ToolStripButton pickUpSpeedButton;
        private System.Windows.Forms.ToolStripButton drawRectangleSpeedButton;
        private System.Windows.Forms.ToolStripButton toolStripButton1;
        private System.Windows.Forms.ToolStripButton drawPointSpeedButton;
        private System.Windows.Forms.ToolStripButton drawLineSpeedButton;
        private System.Windows.Forms.ToolStripButton drawPolygonSpeedButton;
        private System.Windows.Forms.ToolStripButton drawHexagonSpeedButton;
        private System.Windows.Forms.ToolStripButton rotateButton;
        private System.Windows.Forms.ToolStripButton scaleUpButton;
        private System.Windows.Forms.ToolStripButton scaleDownButton;
        private System.Windows.Forms.ToolStripButton groupButton;
        private System.Windows.Forms.ToolStripButton ungroupButton;
        private System.Windows.Forms.ToolStripMenuItem aboutToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem changeFillColorToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem changeBorderColorToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem changeBorderWidthToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem changeOpacityToolStripMenuItem;
        private System.Windows.Forms.ColorDialog colorDialog1;
        private System.Windows.Forms.ToolStripMenuItem helpToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem imageToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem editToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStrip speedMenu;
        private System.Windows.Forms.StatusStrip statusBar;
        private System.Windows.Forms.MenuStrip mainMenu;
    }
}