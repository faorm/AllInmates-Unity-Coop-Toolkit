using System;

namespace AllInmates.Coop
{
    public enum Step { Invalid, Reset, Advanced, Opened, AlreadyOpen }

    // One instance per round, owned by the host. Slots start at zero.
    public sealed class CellRound
    {
        private readonly int[] order;
        private readonly int[] progress;
        public int OpenCells { get; private set; }
        public bool AllOpen => OpenCells == progress.Length;

        public CellRound(int players, params int[] sequence)
        {
            if (players < 1 || players > 4)
                throw new ArgumentOutOfRangeException(nameof(players));
            if (sequence == null || sequence.Length == 0)
                throw new ArgumentException("Supply at least one tile.", nameof(sequence));
            order = (int[])sequence.Clone();
            progress = new int[players];
        }

        public int Progress(int slot) => progress[slot];

        public Step Press(int slot, int tile)
        {
            if (slot < 0 || slot >= progress.Length || Array.IndexOf(order, tile) < 0)
                return Step.Invalid;
            int index = progress[slot];
            if (index == order.Length) return Step.AlreadyOpen;
            if (tile != order[index])
            {
                progress[slot] = 0;
                return Step.Reset;
            }
            progress[slot]++;
            if (progress[slot] < order.Length) return Step.Advanced;
            OpenCells++;
            return Step.Opened;
        }
    }
}
