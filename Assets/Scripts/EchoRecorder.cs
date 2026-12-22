using EchoCrew.Core;
using UnityEngine;

namespace EchoCrew
{
    /// <summary>Records a tracked hand, then drives a ghost object along the same path.</summary>
    public sealed class EchoRecorder : MonoBehaviour
    {
        [SerializeField] private Transform hand;
        [SerializeField] private Transform ghost;
        [SerializeField] private float loopSeconds = 10f;

        private EchoLoop _loop = new EchoLoop();
        private float _clock;
        private bool _recording;

        public void StartRecording()
        {
            _loop = new EchoLoop();
            _clock = 0f;
            _recording = true;
            ghost.gameObject.SetActive(false);
        }

        private void Update()
        {
            _clock += Time.deltaTime;
            if (_recording)
            {
                var p = hand.position;
                _loop.Add(_clock, new System.Numerics.Vector3(p.x, p.y, p.z));
                if (_clock < loopSeconds) return;
                _recording = false;
                _clock = 0f;
                ghost.gameObject.SetActive(true);
            }
            if (_loop.Duration <= 0f) return;
            var s = _loop.Sample(_clock);
            ghost.position = new Vector3(s.X, s.Y, s.Z);
        }
    }
}
