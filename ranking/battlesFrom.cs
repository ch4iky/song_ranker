using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ranking
{
    public partial class battlesFrom : Form
    {
        // --- State ---
        private int _maxBattles;
        private Func<int> _getRemaining;
        private TaskCompletionSource<Song> _tcs;
        private Song _a, _b;

        public battlesFrom()
        {
            InitializeComponent();

            FormClosing += (s, e) =>
            {
                if (_tcs != null)
                    _tcs.TrySetResult(null);
            };
        }

        // ==========================================
        // Battle API (Called by Form1)
        // ==========================================
        public void Configure(int maxBattles, Func<int> getRemaining)
        {
            _maxBattles = maxBattles;
            _getRemaining = getRemaining;
        }

        public Task<Song> NextBattleAsync(Song a, Song b, int battleNumber)
        {
            _a = a;
            _b = b;
            _tcs = new TaskCompletionSource<Song>();

            int remaining = _getRemaining();
            lblProgress.Text = battleNumber.ToString();// "Battle #" + battleNumber + " • " + remaining + " left";

            btnSongA.Text = a.Title + "\n" + a.Artist;
            btnSongB.Text = b.Title + "\n" + b.Artist;
            btnSongA.Enabled = true;
            btnSongB.Enabled = true;

            if (_maxBattles > 0)
            {
                int completed = _maxBattles - remaining;
                int percent = (int)Math.Ceiling(completed * 100.0 / _maxBattles);
                percent = Math.Max(0, Math.Min(100, percent));
                Progbar_status.Value = percent;
            }

            return _tcs.Task;
        }

        // ==========================================
        // Event Handlers (wired in designer)
        // ==========================================
        private void btnSongA_Click(object sender, EventArgs e)
        {
            btnSongA.Enabled = false;
            btnSongB.Enabled = false;
            _tcs?.TrySetResult(_a);
        }

        private void btnSongB_Click(object sender, EventArgs e)
        {
            btnSongA.Enabled = false;
            btnSongB.Enabled = false;
            _tcs?.TrySetResult(_b);
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            _tcs?.TrySetResult(null);
            Close();
        }

        private void lblProgress_Click(object sender, EventArgs e)
        {

        }

        private void battlesFrom_Load(object sender, EventArgs e)
        {
        }
    }
}