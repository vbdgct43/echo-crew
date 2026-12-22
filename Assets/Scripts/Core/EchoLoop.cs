using System.Collections.Generic;
using System.Numerics;

namespace EchoCrew.Core
{
    /// <summary>A recorded hand path that replays on a loop.</summary>
    public sealed class EchoLoop
    {
        private readonly List<(float Time, Vector3 Position)> _samples = new List<(float, Vector3)>();

        public float Duration => _samples.Count == 0 ? 0f : _samples[_samples.Count - 1].Time;

        public void Add(float time, Vector3 position)
        {
            if (_samples.Count > 0 && time <= Duration) return;
            _samples.Add((time, position));
        }

        public Vector3 Sample(float time)
        {
            if (_samples.Count == 0) return Vector3.Zero;
            if (Duration <= 0f) return _samples[0].Position;
            float t = time % Duration;
            for (int i = 1; i < _samples.Count; i++)
            {
                if (_samples[i].Time < t) continue;
                var a = _samples[i - 1];
                var b = _samples[i];
                float k = (t - a.Time) / (b.Time - a.Time);
                return Vector3.Lerp(a.Position, b.Position, k < 0f ? 0f : k);
            }
            return _samples[_samples.Count - 1].Position;
        }
    }
}
