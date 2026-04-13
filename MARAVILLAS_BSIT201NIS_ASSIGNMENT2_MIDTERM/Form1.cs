using System;
using System.Drawing;
using System.Windows.Forms;

namespace MARAVILLAS_BSIT201NIS_ASSIGNMENT2_MIDTERM
{
    public partial class MDIProductivityDashboard : Form
    {
        public MDIProductivityDashboard()
        {
            InitializeComponent();
        }

        private void OpenChild<T>(Func<T> create) where T : Form
        {
            foreach (Form open in MdiChildren)
            {
                if (open.GetType() == typeof(T))
                {
                    open.BringToFront();
                    open.Focus();
                    return;
                }
            }
            T child = create();
            child.MdiParent = this;
            child.Show();
        }

        private void menuDailyPlanner_Click(object sender, EventArgs e)
        {
            OpenChild(() => new DailyPlannerForm());
        }

        private void menuHabitTracker_Click(object sender, EventArgs e)
        {
            OpenChild(() => new HabitTrackerForm());
        }

        private void menuNotes_Click(object sender, EventArgs e)
        {
            OpenChild(() => new NotesJournalForm());
        }

        private void menuFocusTimer_Click(object sender, EventArgs e)
        {
            OpenChild(() => new FocusTimerForm());
        }

        private void menuAbout_Click(object sender, EventArgs e)
        {
            OpenChild(() => new AboutForm());
        }

        private void menuExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void menuCascade_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.Cascade);
        }

        private void menuTileHorizontal_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void menuTileVertical_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.TileVertical);
        }
    }

    internal sealed class DailyPlannerForm : Form
    {
        private TextBox txtTask;
        private ComboBox cmbPriority;
        private Button btnAdd;
        private Button btnClear;
        private ListBox lstTasks;

        public DailyPlannerForm()
        {
            Text = "Daily Planner";
            Size = new Size(420, 360);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            var lblTask = new Label { Text = "Task Name", Location = new Point(12, 15), AutoSize = true };
            txtTask = new TextBox { Location = new Point(12, 35), Width = 380 };
            var lblPri = new Label { Text = "Priority", Location = new Point(12, 68), AutoSize = true };
            cmbPriority = new ComboBox { Location = new Point(12, 88), Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbPriority.Items.AddRange(new object[] { "High", "Medium", "Low" });
            cmbPriority.SelectedIndex = 1;
            btnAdd = new Button { Text = "Add Task", Location = new Point(12, 125), Width = 100 };
            btnClear = new Button { Text = "Clear", Location = new Point(120, 125), Width = 100 };
            lstTasks = new ListBox { Location = new Point(12, 165), Size = new Size(380, 140) };

            btnAdd.Click += BtnAdd_Click;
            btnClear.Click += BtnClear_Click;

            Controls.AddRange(new Control[] { lblTask, txtTask, lblPri, cmbPriority, btnAdd, btnClear, lstTasks });
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtTask.Text))
                {
                    MessageBox.Show("Task name cannot be empty.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (cmbPriority.SelectedItem == null)
                {
                    MessageBox.Show("Select a priority.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                lstTasks.Items.Add($"[{cmbPriority.SelectedItem}] {txtTask.Text.Trim()}");
                txtTask.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            try
            {
                lstTasks.Items.Clear();
                txtTask.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    internal sealed class HabitTrackerForm : Form
    {
        private TextBox txtHabit;
        private Button btnAdd;
        private Button btnDone;
        private ListBox lstPending;
        private ListBox lstCompleted;

        public HabitTrackerForm()
        {
            Text = "Habit Tracker";
            Size = new Size(440, 400);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            var lbl = new Label { Text = "Habit Name", Location = new Point(12, 15), AutoSize = true };
            txtHabit = new TextBox { Location = new Point(12, 35), Width = 400 };
            btnAdd = new Button { Text = "Add Habit", Location = new Point(12, 70), Width = 100 };
            btnDone = new Button { Text = "Mark as Done", Location = new Point(120, 70), Width = 110 };
            var lblP = new Label { Text = "Active", Location = new Point(12, 108), AutoSize = true };
            var lblC = new Label { Text = "Completed", Location = new Point(220, 108), AutoSize = true };
            lstPending = new ListBox { Location = new Point(12, 128), Size = new Size(190, 200) };
            lstCompleted = new ListBox { Location = new Point(220, 128), Size = new Size(192, 200) };

            btnAdd.Click += BtnAdd_Click;
            btnDone.Click += BtnDone_Click;

            Controls.AddRange(new Control[] { lbl, txtHabit, btnAdd, btnDone, lblP, lblC, lstPending, lstCompleted });
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtHabit.Text))
                {
                    MessageBox.Show("Habit name cannot be empty.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                lstPending.Items.Add(txtHabit.Text.Trim());
                txtHabit.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDone_Click(object sender, EventArgs e)
        {
            try
            {
                if (lstPending.SelectedItem == null)
                {
                    MessageBox.Show("Select a habit to mark as done.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                lstCompleted.Items.Add(lstPending.SelectedItem.ToString());
                lstPending.Items.Remove(lstPending.SelectedItem);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    internal sealed class NotesJournalForm : Form
    {
        private TextBox txtNotes;
        private Button btnSave;
        private Button btnClear;
        private ListBox lstSaved;

        public NotesJournalForm()
        {
            Text = "Notes / Journal";
            Size = new Size(480, 420);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            txtNotes = new TextBox { Location = new Point(12, 12), Size = new Size(440, 200), Multiline = true, ScrollBars = ScrollBars.Vertical, AcceptsReturn = true };
            btnSave = new Button { Text = "Save Note", Location = new Point(12, 222), Width = 100 };
            btnClear = new Button { Text = "Clear", Location = new Point(120, 222), Width = 100 };
            lstSaved = new ListBox { Location = new Point(12, 260), Size = new Size(440, 100) };

            btnSave.Click += BtnSave_Click;
            btnClear.Click += BtnClear_Click;

            Controls.AddRange(new Control[] { txtNotes, btnSave, btnClear, lstSaved });
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtNotes.Text))
                {
                    MessageBox.Show("Note cannot be empty.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                string line = txtNotes.Text.Trim().Replace(Environment.NewLine, " ");
                if (line.Length > 80) line = line.Substring(0, 80) + "...";
                lstSaved.Items.Add(DateTime.Now.ToString("g") + " — " + line);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            try
            {
                txtNotes.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    internal sealed class FocusTimerForm : Form
    {
        private TextBox txtMinutes;
        private Button btnStart;
        private Button btnStop;
        private Label lblCountdown;
        private Timer timer;

        public FocusTimerForm()
        {
            Text = "Focus Timer";
            Size = new Size(360, 220);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            var lbl = new Label { Text = "Time (minutes)", Location = new Point(12, 15), AutoSize = true };
            txtMinutes = new TextBox { Location = new Point(12, 35), Width = 120 };
            btnStart = new Button { Text = "Start", Location = new Point(12, 70), Width = 80 };
            btnStop = new Button { Text = "Stop", Location = new Point(100, 70), Width = 80 };
            lblCountdown = new Label { Text = "00:00", Location = new Point(12, 115), AutoSize = true, Font = new Font(FontFamily.GenericSansSerif, 18f, FontStyle.Bold) };

            timer = new Timer { Interval = 1000 };
            timer.Tick += Timer_Tick;

            btnStart.Click += BtnStart_Click;
            btnStop.Click += BtnStop_Click;
            FormClosed += (s, e) => { timer.Stop(); timer.Dispose(); };

            Controls.AddRange(new Control[] { lbl, txtMinutes, btnStart, btnStop, lblCountdown });
        }

        private int remainingSeconds;

        private void BtnStart_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtMinutes.Text))
                {
                    MessageBox.Show("Enter minutes.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                double minutes = double.Parse(txtMinutes.Text.Trim());
                if (minutes <= 0)
                {
                    MessageBox.Show("Minutes must be greater than zero.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                remainingSeconds = (int)Math.Round(minutes * 60);
                if (remainingSeconds <= 0)
                {
                    MessageBox.Show("Time too small.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                timer.Start();
                UpdateLabel();
            }
            catch (FormatException)
            {
                MessageBox.Show("Enter a valid number for minutes.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (OverflowException)
            {
                MessageBox.Show("Number is too large.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnStop_Click(object sender, EventArgs e)
        {
            try
            {
                timer.Stop();
                remainingSeconds = 0;
                lblCountdown.Text = "00:00";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            try
            {
                if (remainingSeconds <= 0)
                {
                    timer.Stop();
                    lblCountdown.Text = "00:00";
                    return;
                }
                remainingSeconds--;
                UpdateLabel();
                if (remainingSeconds == 0)
                {
                    timer.Stop();
                    MessageBox.Show("Focus session finished.", "Timer", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                timer.Stop();
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateLabel()
        {
            int m = remainingSeconds / 60;
            int s = remainingSeconds % 60;
            lblCountdown.Text = $"{m:D2}:{s:D2}";
        }
    }

    internal sealed class AboutForm : Form
    {
        public AboutForm()
        {
            Text = "About";
            Size = new Size(400, 220);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            var lbl = new Label
            {
                AutoSize = false,
                Size = new Size(360, 140),
                Location = new Point(12, 12),
                Text = "Productivity & Habit Tracker MDI System\r\n\r\nTracks tasks, habits, notes, and focus sessions.\r\n\r\nDeveloper: Maravillas\r\nVersion: 1.0"
            };
            Controls.Add(lbl);
        }
    }
}
