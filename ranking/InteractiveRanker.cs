using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ranking
{
    public class InteractiveRanker
    {
        private readonly Dictionary<Tuple<int, int>, int> _winners = new Dictionary<Tuple<int, int>, int>();
        private int _battlesAsked;

        public int BattlesAsked { get { return _battlesAsked; } }
        public int TotalSongs { get; private set; }
        public int MaxBattles { get; private set; }
        public Func<Song, Song, Task<Song>> AskUser { get; private set; }

        public InteractiveRanker(int totalSongs, Func<Song, Song, Task<Song>> askUser)
        {
            TotalSongs = totalSongs;
            AskUser = askUser;
            MaxBattles = ComputeComparisonCount(totalSongs);
        }

        public int BattlesRemaining
        {
            get { return Math.Max(0, MaxBattles - _winners.Count); }
        }

        public Task<List<Song>> RankAsync(List<Song> songs)
        {
            return MergeSortAsync(songs);
        }

        private async Task<List<Song>> MergeSortAsync(List<Song> items)
        {
            if (items.Count <= 1)
                return new List<Song>(items);

            int mid = items.Count / 2;
            var left = await MergeSortAsync(items.GetRange(0, mid));
            var right = await MergeSortAsync(items.GetRange(mid, items.Count - mid));
            return await MergeAsync(left, right);
        }

        private async Task<List<Song>> MergeAsync(List<Song> left, List<Song> right)
        {
            var result = new List<Song>(left.Count + right.Count);
            int i = 0, j = 0;

            while (i < left.Count && j < right.Count)
            {
                if (await ComesBeforeAsync(left[i], right[j]))
                    result.Add(left[i++]);
                else
                    result.Add(right[j++]);
            }

            while (i < left.Count) result.Add(left[i++]);
            while (j < right.Count) result.Add(right[j++]);
            return result;
        }

        private async Task<bool> ComesBeforeAsync(Song a, Song b)
        {
            var key = Tuple.Create(a.Id, b.Id);
            var reverseKey = Tuple.Create(b.Id, a.Id);
            int winnerId;

            if (_winners.TryGetValue(key, out winnerId))
                return winnerId == a.Id;
            if (_winners.TryGetValue(reverseKey, out winnerId))
                return winnerId == a.Id;

            var winner = await AskUser(a, b);
            _winners[key] = winner.Id;
            _battlesAsked++;
            return winner.Id == a.Id;
        }

        private static int ComputeComparisonCount(int n)
        {
            if (n <= 1) return 0;
            double log2n = Math.Log(n) / Math.Log(2.0);   // ← FIX
            return (int)Math.Ceiling(n * log2n - n + 1);
        }
    }
}