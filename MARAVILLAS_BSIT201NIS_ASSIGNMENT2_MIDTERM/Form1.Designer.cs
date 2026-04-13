namespace MARAVILLAS_BSIT201NIS_ASSIGNMENT2_MIDTERM
{
    partial class MDIProductivityDashboard
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.menuStripMain = new System.Windows.Forms.MenuStrip();
            this.menuDashboard = new System.Windows.Forms.ToolStripMenuItem();
            this.menuDailyPlanner = new System.Windows.Forms.ToolStripMenuItem();
            this.menuHabitTracker = new System.Windows.Forms.ToolStripMenuItem();
            this.menuNotes = new System.Windows.Forms.ToolStripMenuItem();
            this.menuFocusTimer = new System.Windows.Forms.ToolStripMenuItem();
            this.menuExit = new System.Windows.Forms.ToolStripMenuItem();
            this.menuWindow = new System.Windows.Forms.ToolStripMenuItem();
            this.menuCascade = new System.Windows.Forms.ToolStripMenuItem();
            this.menuTileHorizontal = new System.Windows.Forms.ToolStripMenuItem();
            this.menuTileVertical = new System.Windows.Forms.ToolStripMenuItem();
            this.menuHelp = new System.Windows.Forms.ToolStripMenuItem();
            this.menuAbout = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMain = new System.Windows.Forms.ToolStrip();
            this.toolBtnDailyPlanner = new System.Windows.Forms.ToolStripButton();
            this.toolBtnHabitTracker = new System.Windows.Forms.ToolStripButton();
            this.toolBtnNotes = new System.Windows.Forms.ToolStripButton();
            this.toolBtnFocusTimer = new System.Windows.Forms.ToolStripButton();
            this.toolBtnAbout = new System.Windows.Forms.ToolStripButton();
            this.menuStripMain.SuspendLayout();
            this.toolStripMain.SuspendLayout();
            this.SuspendLayout();
            this.menuStripMain.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuDashboard,
            this.menuWindow,
            this.menuHelp});
            this.menuStripMain.Location = new System.Drawing.Point(0, 0);
            this.menuStripMain.Name = "menuStripMain";
            this.menuStripMain.Size = new System.Drawing.Size(984, 24);
            this.menuStripMain.TabIndex = 0;
            this.menuStripMain.Text = "menuStrip1";
            this.menuDashboard.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuDailyPlanner,
            this.menuHabitTracker,
            this.menuNotes,
            this.menuFocusTimer,
            this.menuExit});
            this.menuDashboard.Name = "menuDashboard";
            this.menuDashboard.Size = new System.Drawing.Size(76, 20);
            this.menuDashboard.Text = "Dashboard";
            this.menuDailyPlanner.Name = "menuDailyPlanner";
            this.menuDailyPlanner.Size = new System.Drawing.Size(180, 22);
            this.menuDailyPlanner.Text = "Daily Planner";
            this.menuDailyPlanner.Click += new System.EventHandler(this.menuDailyPlanner_Click);
            this.menuHabitTracker.Name = "menuHabitTracker";
            this.menuHabitTracker.Size = new System.Drawing.Size(180, 22);
            this.menuHabitTracker.Text = "Habit Tracker";
            this.menuHabitTracker.Click += new System.EventHandler(this.menuHabitTracker_Click);
            this.menuNotes.Name = "menuNotes";
            this.menuNotes.Size = new System.Drawing.Size(180, 22);
            this.menuNotes.Text = "Notes";
            this.menuNotes.Click += new System.EventHandler(this.menuNotes_Click);
            this.menuFocusTimer.Name = "menuFocusTimer";
            this.menuFocusTimer.Size = new System.Drawing.Size(180, 22);
            this.menuFocusTimer.Text = "Focus Timer";
            this.menuFocusTimer.Click += new System.EventHandler(this.menuFocusTimer_Click);
            this.menuExit.Name = "menuExit";
            this.menuExit.Size = new System.Drawing.Size(180, 22);
            this.menuExit.Text = "Exit";
            this.menuExit.Click += new System.EventHandler(this.menuExit_Click);
            this.menuWindow.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuCascade,
            this.menuTileHorizontal,
            this.menuTileVertical});
            this.menuWindow.Name = "menuWindow";
            this.menuWindow.Size = new System.Drawing.Size(63, 20);
            this.menuWindow.Text = "Window";
            this.menuCascade.Name = "menuCascade";
            this.menuCascade.Size = new System.Drawing.Size(180, 22);
            this.menuCascade.Text = "Cascade";
            this.menuCascade.Click += new System.EventHandler(this.menuCascade_Click);
            this.menuTileHorizontal.Name = "menuTileHorizontal";
            this.menuTileHorizontal.Size = new System.Drawing.Size(180, 22);
            this.menuTileHorizontal.Text = "Tile Horizontal";
            this.menuTileHorizontal.Click += new System.EventHandler(this.menuTileHorizontal_Click);
            this.menuTileVertical.Name = "menuTileVertical";
            this.menuTileVertical.Size = new System.Drawing.Size(180, 22);
            this.menuTileVertical.Text = "Tile Vertical";
            this.menuTileVertical.Click += new System.EventHandler(this.menuTileVertical_Click);
            this.menuHelp.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuAbout});
            this.menuHelp.Name = "menuHelp";
            this.menuHelp.Size = new System.Drawing.Size(44, 20);
            this.menuHelp.Text = "Help";
            this.menuAbout.Name = "menuAbout";
            this.menuAbout.Size = new System.Drawing.Size(180, 22);
            this.menuAbout.Text = "About";
            this.menuAbout.Click += new System.EventHandler(this.menuAbout_Click);
            this.toolStripMain.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolBtnDailyPlanner,
            this.toolBtnHabitTracker,
            this.toolBtnNotes,
            this.toolBtnFocusTimer,
            this.toolBtnAbout});
            this.toolStripMain.Location = new System.Drawing.Point(0, 24);
            this.toolStripMain.Name = "toolStripMain";
            this.toolStripMain.Size = new System.Drawing.Size(984, 25);
            this.toolStripMain.TabIndex = 1;
            this.toolStripMain.Text = "toolStrip1";
            this.toolBtnDailyPlanner.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolBtnDailyPlanner.Name = "toolBtnDailyPlanner";
            this.toolBtnDailyPlanner.Size = new System.Drawing.Size(78, 22);
            this.toolBtnDailyPlanner.Text = "Daily Planner";
            this.toolBtnDailyPlanner.Click += new System.EventHandler(this.menuDailyPlanner_Click);
            this.toolBtnHabitTracker.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolBtnHabitTracker.Name = "toolBtnHabitTracker";
            this.toolBtnHabitTracker.Size = new System.Drawing.Size(79, 22);
            this.toolBtnHabitTracker.Text = "Habit Tracker";
            this.toolBtnHabitTracker.Click += new System.EventHandler(this.menuHabitTracker_Click);
            this.toolBtnNotes.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolBtnNotes.Name = "toolBtnNotes";
            this.toolBtnNotes.Size = new System.Drawing.Size(45, 22);
            this.toolBtnNotes.Text = "Notes";
            this.toolBtnNotes.Click += new System.EventHandler(this.menuNotes_Click);
            this.toolBtnFocusTimer.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolBtnFocusTimer.Name = "toolBtnFocusTimer";
            this.toolBtnFocusTimer.Size = new System.Drawing.Size(76, 22);
            this.toolBtnFocusTimer.Text = "Focus Timer";
            this.toolBtnFocusTimer.Click += new System.EventHandler(this.menuFocusTimer_Click);
            this.toolBtnAbout.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolBtnAbout.Name = "toolBtnAbout";
            this.toolBtnAbout.Size = new System.Drawing.Size(44, 22);
            this.toolBtnAbout.Text = "About";
            this.toolBtnAbout.Click += new System.EventHandler(this.menuAbout_Click);
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(984, 561);
            this.Controls.Add(this.toolStripMain);
            this.Controls.Add(this.menuStripMain);
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStripMain;
            this.Name = "MDIProductivityDashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Productivity & Habit Tracker";
            this.menuStripMain.ResumeLayout(false);
            this.menuStripMain.PerformLayout();
            this.toolStripMain.ResumeLayout(false);
            this.toolStripMain.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.MenuStrip menuStripMain;
        private System.Windows.Forms.ToolStripMenuItem menuDashboard;
        private System.Windows.Forms.ToolStripMenuItem menuDailyPlanner;
        private System.Windows.Forms.ToolStripMenuItem menuHabitTracker;
        private System.Windows.Forms.ToolStripMenuItem menuNotes;
        private System.Windows.Forms.ToolStripMenuItem menuFocusTimer;
        private System.Windows.Forms.ToolStripMenuItem menuExit;
        private System.Windows.Forms.ToolStripMenuItem menuWindow;
        private System.Windows.Forms.ToolStripMenuItem menuCascade;
        private System.Windows.Forms.ToolStripMenuItem menuTileHorizontal;
        private System.Windows.Forms.ToolStripMenuItem menuTileVertical;
        private System.Windows.Forms.ToolStripMenuItem menuHelp;
        private System.Windows.Forms.ToolStripMenuItem menuAbout;
        private System.Windows.Forms.ToolStrip toolStripMain;
        private System.Windows.Forms.ToolStripButton toolBtnDailyPlanner;
        private System.Windows.Forms.ToolStripButton toolBtnHabitTracker;
        private System.Windows.Forms.ToolStripButton toolBtnNotes;
        private System.Windows.Forms.ToolStripButton toolBtnFocusTimer;
        private System.Windows.Forms.ToolStripButton toolBtnAbout;
    }
}
