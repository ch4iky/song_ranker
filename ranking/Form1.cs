using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace ranking
{

    public partial class Form1 : Form
    {
        private List<Song> songs = new List<Song>();
        private InteractiveRanker? rankerRef;

        private Image _imageToSpin;
        private float _angle = 0f;



        public Form1()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            _imageToSpin = Properties.Resources.blue_star;

            timer1.Interval = 16; // ~60 FPS
            timer1.Tick += timer1_Tick;
           picboxstar1.Paint +=picboxstar1_Paint;
            picboxstar2.Paint += picboxstar1_Paint;
            timer1.Start();
        }



        // ---------- Import ----------

        private void btnImportList_Click(object sender, EventArgs e)
        {
            using (var dlg = new OpenFileDialog())
            {
                dlg.Filter = "text files (*.txt)|*.txt|All files (*.*)|*.*";
                dlg.Title = "Select a Text file";

                // FIX: was inverted (== -> !=)
                if (dlg.ShowDialog() != DialogResult.OK)
                    return;

                try
                {
                    songs = Parse(dlg.FileName);

                    lstRanking.Items.Clear();          // FIX: typo Itejms
                    foreach (var s in songs)
                        lstRanking.Items.Add(s.ToString());

                    lblStatus.Text = $"{songs.Count} songs loaded";
                    btnRank.Enabled = songs.Count >= 2;
                    lstRanking.Visible = true;
                    btnRank.Visible = true;
                    lblStatus.Visible = true;

                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, "Error reading file: " + ex.Message,
                        "Import failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        public static List<Song> Parse(string filePath)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException("File not found: " + filePath);

            var list = new List<Song>();
            var lines = File.ReadAllLines(filePath);
            int id = 1;

            foreach (var raw in lines)
            {
                var line = raw.Trim();
                if (string.IsNullOrWhiteSpace(line) || line.StartsWith("#"))
                    continue;

                var parts = line.Split('|');
                if (parts.Length < 2)
                    throw new FormatException(
                        $"Invalid line (expected 'Title | Artist'): {raw}");

                list.Add(new Song
                {
                    Id = id++,
                    Title = parts[0].Trim(),
                    Artist = parts[1].Trim()
                });
            }

            if (list.Count < 2)
                throw new InvalidOperationException("Need at least 2 songs to rank.");

            return list;
        }

        // ---------- Rank ----------

        // FIX: renamed from btnRank -> btnRank_Click
        private async void btnRank_Click(object sender, EventArgs e)
        {
            btnRank.Enabled = false;
            btnImportList.Enabled = false;
            lstRanking.Items.Clear();

            // 1. Create the ONE battle form for this session
            var battle = new battlesFrom();

            // 2. Build the ranker. Each AskUser call re-uses `battle`.
            var ranker = new InteractiveRanker(songs.Count, async (a, b) =>
            {
                // Update the form for the new battle and await the click
                var winner = await battle.NextBattleAsync(
                    a, b,
                    rankerRef!.BattlesAsked + 1);

                if (winner == null)
                    throw new OperationCanceledException();

                lblStatus.Text =
                    $"Battle {rankerRef!.BattlesAsked} done — " +
                    $"~{rankerRef!.BattlesRemaining} left";

                return winner;
            });

            rankerRef = ranker;

            // 3. Configure the form with live state
            battle.Configure(ranker.MaxBattles, () => ranker.BattlesRemaining);

            // 4. Show the form ONCE. We use Show() so it's non-blocking,
            //    but we await a "closed" event so we know when the user
            //    cancelled or the session ended.
            var closedTcs = new TaskCompletionSource<bool>();
            battle.FormClosed += (s, args) => closedTcs.TrySetResult(true);
            battle.Show();

            try
            {
                var ranked = await ranker.RankAsync(songs);

                foreach (var s in ranked)
                    lstRanking.Items.Add(s.ToString());

                lblStatus.Text = $"Done — {ranker.BattlesAsked} battles.";
            }
            catch (OperationCanceledException)
            {
                lblStatus.Text = "Ranking cancelled.";
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblStatus.Text = "Something went wrong.";
            }
            finally
            {
                // 5. Close the battle form once (if it's still open)
                if (!battle.IsDisposed)
                    battle.Close();

                btnRank.Enabled = true;
                btnImportList.Enabled = true;
            }
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            lstRanking.Visible = false;
            btnRank.Visible = false;
            lblStatus.Visible = false;


        }

        private void button1_Click(object sender, EventArgs e)
        {
            
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            _angle += 2f;
            if (_angle >= 360f) _angle = 0f;

            // Trigger the PictureBox to redraw
            picboxstar1.Invalidate();
            picboxstar2.Invalidate();

        }

        private void picboxstar1_Paint(object sender, PaintEventArgs e)
        {
            DrawRotate(e.Graphics, picboxstar1, _imageToSpin,_angle);
        }
        private void picboxstar2_Paint(object sender, PaintEventArgs e)
        {
            DrawRotate(e.Graphics, picboxstar2, _imageToSpin, _angle);
        }

        private void DrawRotate (Graphics g, PictureBox box, Image img, float angle)
        {
            if (img == null) return;

            g.InterpolationMode = InterpolationMode.HighQualityBicubic;

            // Move origin to center, rotate, and move back
            g.TranslateTransform(box.Width / 2f, box.Height / 2f);
            g.RotateTransform(angle);
            g.TranslateTransform(-box.Width / 2f, -box.Height / 2f);

            g.DrawImage(img, new Rectangle(0, 0, box.Width, box.Height));
        }
    } 

    // ---------- Song ----------

    public class Song
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string Artist { get; set; } = "";
        public override string ToString() => $"{Title} - {Artist}";
    }

    // ---------- MergeSort ----------

    public static class MergeSort
    {
        public static List<T> Sort<T>(List<T> items, Func<T, T, bool> comesBefore)
        {
            if (items.Count <= 1)
                return new List<T>(items);

            int mid = items.Count / 2;
            var left = Sort(items.GetRange(0, mid), comesBefore);
            var right = Sort(items.GetRange(mid, items.Count - mid), comesBefore);
            return Merge(left, right, comesBefore);
        }

        private static List<T> Merge<T>(
            List<T> left, List<T> right, Func<T, T, bool> comesBefore)
        {
            var result = new List<T>(left.Count + right.Count);
            int i = 0, j = 0;

            while (i < left.Count && j < right.Count)
            {
                if (comesBefore(left[i], right[j]))
                    result.Add(left[i++]);
                else
                    result.Add(right[j++]);
            }

            while (i < left.Count) result.Add(left[i++]);
            while (j < right.Count) result.Add(right[j++]);
            return result;
        }
    }
}   