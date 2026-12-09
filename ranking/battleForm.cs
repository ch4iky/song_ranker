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
        private readonly Song _a, _b;
        private readonly int _battleNumber;
        private readonly Func<int> _getRemaining;
        private TaskCompletionSource<Song> _tcs = new TaskCompletionSource<Song>();

        public battleForm(Song a, Song b, int battleNumber, Func<int> getRemaining)
        {
            InitializeComponent();

            _a = a;
            _b = b;
            _battleNumber = battleNumber;
            _getRemaining = getRemaining;

            btnSongA.Text = a.Title + "\n" + a.Artist;
            btnSongB.Text = b.Title + "\n" + b.Artist;
            lblProgress.Text = "Battle #" + _battleNumber + " , " + _getRemaining() + " left";

            FormClosing += (s, e) => _tcs.TrySetResult(null);
        }

        private void battleForm_Load(object sender, EventArgs e)
        {
        }

        private void btnSongA_Click(object sender, EventArgs e)
        {
            Pick(_a);
        }

        private void btnSongB_Click(object sender, EventArgs e)
        {
            Pick(_b);
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Cancel();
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