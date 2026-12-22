using System.Collections.Generic;
using System.Numerics;

namespace EchoCrew.Core
{
    public static class PadPuzzle
    {
        /// <summary>True when every pad is covered by its own hand or ghost.</summary>
        public static bool IsSolved(IReadOnlyList<Vector3> pads, IReadOnlyList<Vector3> hands, float radius)
        {
            var used = new bool[hands.Count];
            foreach (var pad in pads)
            {
                bool covered = false;
                for (int i = 0; i < hands.Count && !covered; i++)
                {
                    if (used[i] || Vector3.Distance(pad, hands[i]) > radius) continue;
                    used[i] = covered = true;
                }
                if (!covered) return false;
            }
            return pads.Count > 0;
        }
    }
}
