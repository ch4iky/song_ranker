using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace ranking
{
    public class battleForm : Form
    {
        // --- Controls ---
        private Label lblProgress;
        private Button btnSongA;
        private Button btnSongB;
        private Label lblVs;
        private Button btnCancel;
        private ProgressBar Progbar_status;

        // --- State ---
        private int _maxBattles;
        private Func<int> _getRemaining;
        private TaskCompletionSource<Song> _tcs;
        private Song _a, _b;

        // --- Colors ---
        private static readonly Color BackColorLightBlue = Color.FromArgb(180, 220, 255);
        private static readonly Color ButtonWhite = Color.White;
        private static readonly Color ButtonBlue = Color.FromArgb(30, 110, 200);
        private static readonly Color LabelBlue = Color.FromArgb(30, 110, 200);
        private static readonly Color LabelWhite = Color.White;
        private static readonly Color Lilac = Color.FromArgb(180, 140, 220);

        public battleForm()
        {
            // Build the UI from scratch
            BuildLayout();

            // Make it responsive
            Resize += (s, e) => LayoutControls();

            // Handle the user clicking the 'X' button to close the form
            FormClosing += (s, e) =>
            {
                if (_tcs != null)
                    _tcs.TrySetResult(null);
            };
        }

        // ==========================================
        // 1. Build the UI
        // ==========================================
        private void BuildLayout()
        {
            Text = "Battle";
            StartPosition = FormStartPosition.CenterParent;
            WindowState = FormWindowState.Maximized;
            MinimumSize = new Size(640, 480);
            BackColor = BackColorLightBlue;

            lblProgress = new Label
            {
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 16, FontStyle.Regular),
                ForeColor = LabelWhite,
                BackColor = LabelBlue
            };

            btnSongA = CreateSongButton();
            btnSongB = CreateSongButton();

            lblVs = new Label
            {
                Text = "VS",
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 16, FontStyle.Regular),
                ForeColor = LabelWhite,
                BackColor = LabelBlue
            };

            Progbar_status = new ProgressBar
            {
                Minimum = 0,
                Maximum = 100,
                Style = ProgressBarStyle.Continuous
            };
            Progbar_status = new ProgressBar
            {
                Minimum = 0,
                Maximum = 100,
                Style = ProgressBarStyle.Continuous
            };
            btnCancel = new Button
            {
                Text = "Cancel",
                Font = new Font("Segoe UI", 14, FontStyle.Regular),
                BackColor = ButtonWhite,
                ForeColor = ButtonBlue,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(140, 48)
            };
            btnCancel.FlatAppearance.BorderColor = ButtonBlue;
            btnCancel.FlatAppearance.BorderSize = 2;

            btnSongA.Click += (s, e) => { DisableSongButtons(); _tcs.TrySetResult(_a); };
            btnSongB.Click += (s, e) => { DisableSongButtons(); _tcs.TrySetResult(_b); };
            btnCancel.Click += (s, e) => { _tcs.TrySetResult(null); Close(); };

            Controls.Add(lblProgress);
            Controls.Add(btnSongA);
            Controls.Add(lblVs);
            Controls.Add(btnSongB);
            Controls.Add(Progbar_status);
            Controls.Add(btnCancel);

            LayoutControls();
        }

        private Button CreateSongButton()
        {
            return new Button
            {
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                ForeColor = ButtonBlue,
                BackColor = ButtonWhite,
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderColor = ButtonBlue, BorderSize = 2 }
            };
        }

        private void DisableSongButtons()
        {
            btnSongA.Enabled = false;
            btnSongB.Enabled = false;
        }

        // ==========================================
        // 2. Layout Controls Dynamically
        // ==========================================
        private void LayoutControls()
        {
            if (lblProgress == null) return;

            int margin = 20;
            int topH = 52;
            int bottomH = 30;
            int vsW = 80;
            int btnH = 48;

            lblProgress.SetBounds(0, 0, ClientSize.Width, topH);
            Progbar_status.SetBounds(0, ClientSize.Height - bottomH, ClientSize.Width, bottomH);

            btnCancel.SetBounds(
                (ClientSize.Width - btnCancel.Width) / 2,
                Progbar_status.Top - btnCancel.Height - margin,
                btnCancel.Width,
                btnCancel.Height);

            int areaTop = topH + margin;
            int areaBottom = btnCancel.Top - margin;
            int areaH = Math.Max(btnH, areaBottom - areaTop);
            int areaW = ClientSize.Width - margin * 2;
            int songW = (areaW - vsW) / 2;

            btnSongA.SetBounds(margin, areaTop, songW, areaH);
            lblVs.SetBounds(margin + songW, areaTop + areaH / 2 - 30, vsW, 60);
            btnSongB.SetBounds(margin + songW + vsW, areaTop, songW, areaH);
        }

        // ==========================================
        // 3. Custom Progress Bar Painting
        // ==========================================
        private void PaintLilacProgressBar(object sender, PaintEventArgs e)
        {
            var pb = (ProgressBar)sender;
            var g = e.Graphics;

            using (var backBrush = new SolidBrush(Color.FromArgb(220, 220, 220)))
                g.FillRectangle(backBrush, 0, 0, pb.Width, pb.Height);

            int range = pb.Maximum - pb.Minimum;
            if (range > 0)
            {
                double fraction = (double)(pb.Value - pb.Minimum) / range;
                int fillWidth = (int)(pb.Width * fraction);

                using (var lilacBrush = new SolidBrush(Lilac))
                    g.FillRectangle(lilacBrush, 0, 0, fillWidth, pb.Height);
            }

            using (var pen = new Pen(ButtonBlue, 1))
                g.DrawRectangle(pen, 0, 0, pb.Width - 1, pb.Height - 1);
        }

        // ==========================================
        // 4. Battle API (Called by Form1)
        // ==========================================
        public void Configure(int maxBattles, Func<int> getRemaining)
        {
            _maxBattles = maxBattles;
            _getRemaining = getRemaining;
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // battleForm
            // 
            this.ClientSize = new System.Drawing.Size(1337, 650);
            this.Name = "battleForm";
            this.Load += new System.EventHandler(this.battleForm_Load);
            this.ResumeLayout(false);

        }

        private void battleForm_Load(object sender, EventArgs e)
        {

        }

        public Task<Song> NextBattleAsync(Song a, Song b, int battleNumber)
        {
            _a = a;
            _b = b;
            _tcs = new TaskCompletionSource<Song>();

            btnSongA.Text = a.Title + "\n" + a.Artist;
            btnSongB.Text = b.Title + "\n" + b.Artist;
            btnSongA.Enabled = true;
            btnSongB.Enabled = true;

            int remaining = _getRemaining();
            lblProgress.Text = "Battle #" + battleNumber + "  •  ~" + remaining + " left";

            if (Progbar_status != null && _maxBattles > 0)
            {
                int completed = _maxBattles - remaining;
                int percent = (int)Math.Ceiling(completed * 100.0 / _maxBattles);
                if (percent < 0) percent = 0;
                if (percent > 100) percent = 100;
                Progbar_status.Value = percent;
                Progbar_status.Invalidate();
            }

            return _tcs.Task;
        }
    }
}