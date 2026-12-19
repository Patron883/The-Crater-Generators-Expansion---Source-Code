using UnityEngine;
using System.Collections.Generic;

namespace CraterGeneratorsMod.Mono.Drones
{
    //Thank you Pazvanti:3
    public class LightDroneEyeBlink : MonoBehaviour
    {/*
        public enum BlinkState { Idle, Tracking }

        private static readonly Color ColorWhite = new Color(1f, 1f, 1f);

        private const float IdleSpeed  = 1.5f; private const float IdleMin  = 0.1f; private const float IdleMax  = 0.8f;
        private const float TrackSpeed = 4f;   private const float TrackMin = 0.5f; private const float TrackMax = 2.5f;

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

            float speed, minInt, maxInt;
            switch (_state)
            {
                case BlinkState.Tracking:
                    speed = TrackSpeed; minInt = TrackMin; maxInt = TrackMax; break;
                default:
                    speed = IdleSpeed; minInt = IdleMin; maxInt = IdleMax; break;
            }

            _t += Time.deltaTime * speed;
            float noise     = Mathf.PerlinNoise(_t, 0f);
            float intensity = Mathf.Lerp(minInt, maxInt, noise);
            Color emission  = ColorWhite * intensity;

            foreach (Material m in _eyeMats)
                m.SetColor("_EmissionColor", emission);
        }

        public void SetState(BlinkState state)
        {
            if (_state == state) return;
            _state = state;
            _t     = 0f;
        }*/
    }
}
