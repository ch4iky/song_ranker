using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ranking
{
    public partial class battleForm : Form
    {

        private int _maxBattles;
        private Func<int> _getRemaining;

        private Song _a, _b;
        private TaskCompletionSource<Song> _tcs; //= new TaskCompletionSource<Song>();

        public battleForm()//)Song a, Song b, int battleNumber, Func<int> getRemaining,int maxBattles)
        {
            InitializeComponent();
            FormClosing += (s, e) =>
            {
                if (_tcs != null)
                    _tcs.TrySetResult(null);
            };

           // int percent = (int)Math.Ceiling(_battleNumber * 100.0 / _maxBattles);

         //  Progbar_status.Value = percent;
        }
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

            btnSongA.Text = a.Title + "\n" + a.Artist;
            btnSongB.Text = b.Title + "\n" + b.Artist;
            btnSongA.Enabled = true;
            btnSongB.Enabled = true;
            int remaining = _getRemaining();

            lblProgress.Text = "Battle #" + battleNumber + " , " + _getRemaining() + " left";
           
            if (Progbar_status != null && _maxBattles > 0)
            {
                int completed = _maxBattles - remaining;
                int percent = (int)Math.Ceiling(completed * 100.0 / _maxBattles);
                if (percent < 0) percent = 0;
                if (percent > 100) percent = 100;
                Progbar_status.Value = percent;
            }

            return _tcs.Task;
        }

        private void battleForm_Load(object sender, EventArgs e)
        {
        
        }

        private void btnSongA_Click(object sender, EventArgs e)
        {
            // Disable instantly so double-clicks don't register
            btnSongA.Enabled = false;
            btnSongB.Enabled = false;
            _tcs.TrySetResult(_a);   // just resolve, don't close
        }

        private void btnSongB_Click(object sender, EventArgs e)
        {
            btnSongA.Enabled = false;
            btnSongB.Enabled = false;
            _tcs.TrySetResult(_b);
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            _tcs.TrySetResult(null);  // null = cancel
            Close();
        }

        private void Pick(Song winner)
        {
            btnSongA.Enabled = false;
            btnSongB.Enabled = false;
            _tcs.TrySetResult(winner);
            Close();
        }

        private void Cancel()
        {
            _tcs.TrySetResult(null);
            Close();
        }
        private void lblVs_Click(object sender, EventArgs e)
        {
        }
        public Task<Song> ShowAndWaitAsync()
        {
            Show();
            return _tcs.Task;
        }
    }
}