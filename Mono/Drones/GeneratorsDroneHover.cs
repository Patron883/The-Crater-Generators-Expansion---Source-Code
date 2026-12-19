using UnityEngine;

namespace CraterGeneratorsMod.Mono.Drones
{
    public class GeneratorsDroneHover : MonoBehaviour
    {/*
        [Header("Hover")]
        [SerializeField] private float targetHeight = 1.5f;
        [SerializeField] private float hoverSpeed   = 3.0f;
        [SerializeField] private float raycastRange = 20.0f;
        [SerializeField] private float bobAmplitude = 0.08f;
        [SerializeField] private float bobFrequency = 1.2f;

        [Header("Self Rotation")]
        [SerializeField] private float selfRotateSpeed = 80f;

        private int   _groundMask;
        private float _bobTimer;

        private void Start()
        {
            _groundMask = ~(LayerMask.GetMask("Player", "Trigger"));
        }

        private void Update()
        {
            ApplyHover();
            transform.Rotate(Vector3.up, selfRotateSpeed * Time.deltaTime, Space.World);
        }

        private void ApplyHover()
        {
            Ray ray = new Ray(transform.position, Vector3.down);
            float desiredY;

            if (Physics.Raycast(ray, out RaycastHit hit, raycastRange, _groundMask))
                desiredY = hit.point.y + targetHeight;
            else
                desiredY = transform.position.y;

            _bobTimer += Time.deltaTime * bobFrequency;
            float bob  = Mathf.Sin(_bobTimer) * bobAmplitude;

            float newY = Mathf.Lerp(
                transform.position.y,
                desiredY + bob,
                Time.deltaTime * hoverSpeed);

            transform.position = new Vector3(transform.position.x, newY, transform.position.z);
        }*/
    }
}
