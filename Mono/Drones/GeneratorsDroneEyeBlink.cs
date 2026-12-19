using UnityEngine;
using System.Collections.Generic;

namespace CraterGeneratorsMod.Mono.Drones
{
    public class GeneratorsDroneEyeBlink : MonoBehaviour
    {/*
        public enum BlinkState { Idle, Tracking, Attacking }

        private static readonly Color ColorIdle     = new Color(0f,   1f,   0.9f);
        private static readonly Color ColorTracking = new Color(0.7f, 0f,   1f);
        private static readonly Color ColorAttack   = new Color(1f,   0f,   0f);

        private const float IdleSpeed   = 1.2f; private const float IdleMin   = 0.3f; private const float IdleMax   = 1.5f;
        private const float TrackSpeed  = 2.5f; private const float TrackMin  = 0.8f; private const float TrackMax  = 3.0f;
        private const float AttackSpeed = 8f;   private const float AttackMin = 0.5f; private const float AttackMax = 4.5f;

        private List<Material> _eyeMats = new List<Material>();
        private float          _t;
        private BlinkState     _state = BlinkState.Idle;

        private void Awake()
        {
            foreach (Renderer rend in GetComponentsInChildren<Renderer>(true))
            {
                foreach (Material m in rend.materials)
                {
                    if (!m.name.Contains("Eyes")) continue;
                    m.EnableKeyword("_EMISSION");
                    _eyeMats.Add(m);
                }
            }
        }

        private void Update()
        {
            if (_eyeMats.Count == 0) return;

            Color col; float speed, minInt, maxInt;
            switch (_state)
            {
                case BlinkState.Tracking:
                    col = ColorTracking; speed = TrackSpeed; minInt = TrackMin; maxInt = TrackMax; break;
                case BlinkState.Attacking:
                    col = ColorAttack; speed = AttackSpeed; minInt = AttackMin; maxInt = AttackMax; break;
                default:
                    col = ColorIdle; speed = IdleSpeed; minInt = IdleMin; maxInt = IdleMax; break;
            }

            _t += Time.deltaTime * speed;
            float intensity = Mathf.Lerp(minInt, maxInt, (Mathf.Sin(_t) + 1f) * 0.5f);
            Color emission  = col * intensity;

            foreach (Material m in _eyeMats)
                m.SetColor("_EmissionColor", emission);
        }

        public void SetState(BlinkState state)
        {
            if (_state == state) return;
            _state = state;
            _t     = 0f;
        }

        public void SetAttacking(bool v) =>
            SetState(v ? BlinkState.Attacking : BlinkState.Tracking);*/
    }
}
