using UnityEngine;

namespace CraterGeneratorsMod.Mono.Drones
{
    public class LightDroneAI : MonoBehaviour
    {/*
        [Header("Detection")]
        [SerializeField] private float detectionRange = 20f;
        [SerializeField] private float patrolRadius   = 30f;
        [SerializeField] private float sightCheckRate = 0.3f;
        [SerializeField] private float losLoseDelay   = 1.5f;

        [Header("Follow / Orbit")]
        [SerializeField] private float orbitRadius   = 3.5f;
        [SerializeField] private float orbitSpeed    = 0.35f;
        [SerializeField] private float moveSpeed     = 4f;
        [SerializeField] private float returnSpeed   = 5f;
        [SerializeField] private float rotationSpeed = 2f;

        [Header("Patrol")]
        [SerializeField] private float patrolRangeAroundSpawn = 5f;
        [SerializeField] private float patrolMoveSpeed        = 1.5f;
        [SerializeField] private float patrolWaitMin          = 2f;
        [SerializeField] private float patrolWaitMax          = 5f;

        [Header("Kollision")]
        [SerializeField] private float collisionRadius = 0.6f;
        [SerializeField] private float stopDistance    = 0.15f;

        private enum State { Patrolling, Following, Returning }
        private State _state = State.Patrolling;

        private Vector3   _spawnPoint;
        private Transform _player;
        private bool      _hasLOS;
        private float     _sightTimer;
        private float     _losLoseTimer;
        private float     _orbitAngle;

        private Vector3 _patrolTarget;
        private float   _patrolWaitTimer;
        private bool    _patrolWaiting;

        private Rigidbody        _rb;
        private LightDroneEyeBlink _eyeBlink;
        private Light            _light;
        private int              _obstacleMask;
        private int              _wallMask;

        private float _lightTargetIntensity = 0f;
        private const float LightMaxIntensity = 1.2f;
        private const float LightFadeSpeed    = 2f;

        private void Start()
        {
            _spawnPoint   = transform.position;
            _obstacleMask = LayerMask.GetMask("Default", "TerrainCollider", "Terrain");
            _wallMask     = LayerMask.GetMask("Default", "TerrainCollider", "Terrain");
            _rb           = GetComponent<Rigidbody>();
            _eyeBlink     = GetComponent<LightDroneEyeBlink>();
            _light        = GetComponentInChildren<Light>();

            Collider droneCol  = GetComponent<Collider>();
            Collider playerCol = Player.main?.GetComponent<Collider>();
            if (droneCol != null && playerCol != null)
                Physics.IgnoreCollision(droneCol, playerCol, true);
            foreach (Collider c in GetComponentsInChildren<Collider>(true))
                if (playerCol != null)
                    Physics.IgnoreCollision(c, playerCol, true);

            PickNewPatrolTarget();
            _eyeBlink?.SetState(LightDroneEyeBlink.BlinkState.Idle);

            if (_light != null) _light.intensity = 0f;
        }

        private void Update()
        {
            if (_player == null) { _player = Player.main?.transform; return; }

            if (_light != null)
            {
                _light.intensity = Mathf.Lerp(
                    _light.intensity,
                    _lightTargetIntensity,
                    Time.deltaTime * LightFadeSpeed);
            }
            _sightTimer += Time.deltaTime;
            if (_sightTimer >= sightCheckRate)
            {
                _sightTimer = 0f;
                bool currentLOS = CheckLineOfSight();
                if (currentLOS) { _hasLOS = true; _losLoseTimer = 0f; }
                else
                {
                    _losLoseTimer += sightCheckRate;
                    if (_losLoseTimer >= losLoseDelay) _hasLOS = false;
                }
            }

            bool playerInZone = Vector3.Distance(_player.position, _spawnPoint) <= patrolRadius;

            switch (_state)
            {
                case State.Patrolling:
                    if (_hasLOS && playerInZone)
                    {
                        _state = State.Following;
                        _orbitAngle = Mathf.Atan2(
                            transform.position.z - _player.position.z,
                            transform.position.x - _player.position.x);
                        _eyeBlink?.SetState(LightDroneEyeBlink.BlinkState.Tracking);
                        _lightTargetIntensity = LightMaxIntensity;
                    }
                    else DoPatrol();
                    break;

                case State.Following:
                    if (!_hasLOS || !playerInZone)
                    {
                        _state = State.Returning;
                        _eyeBlink?.SetState(LightDroneEyeBlink.BlinkState.Idle);
                        _lightTargetIntensity = 0f;
                    }
                    else DoFollow();
                    break;

                case State.Returning:
                    if (_hasLOS && playerInZone)
                    {
                        _state = State.Following;
                        _eyeBlink?.SetState(LightDroneEyeBlink.BlinkState.Tracking);
                        _lightTargetIntensity = LightMaxIntensity;
                        break;
                    }
                    DoReturn();
                    if (Vector3.Distance(transform.position, _spawnPoint) < 0.5f)
                    {
                        _state = State.Patrolling;
                        PickNewPatrolTarget();
                        _eyeBlink?.SetState(LightDroneEyeBlink.BlinkState.Idle);
                    }
                    break;
            }
        }

        private void DoPatrol()
        {
            if (_patrolWaiting)
            {
                _patrolWaitTimer -= Time.deltaTime;
                if (_patrolWaitTimer <= 0f) { _patrolWaiting = false; PickNewPatrolTarget(); }
                return;
            }
            MoveTowardsXZ(_patrolTarget, patrolMoveSpeed);
            float flatDist = new Vector2(
                transform.position.x - _patrolTarget.x,
                transform.position.z - _patrolTarget.z).magnitude;
            if (flatDist < 0.4f)
            {
                _patrolWaiting   = true;
                _patrolWaitTimer = Random.Range(patrolWaitMin, patrolWaitMax);
            }
        }

        private void PickNewPatrolTarget()
        {
            Vector2 rand = Random.insideUnitCircle * patrolRangeAroundSpawn;
            _patrolTarget = _spawnPoint + new Vector3(rand.x, 0, rand.y);
        }

        private void DoFollow()
        {
            _orbitAngle += orbitSpeed * Time.deltaTime;
            Vector3 orbitOffset = new Vector3(
                Mathf.Cos(_orbitAngle) * orbitRadius, 0f,
                Mathf.Sin(_orbitAngle) * orbitRadius);
            Vector3 orbitTarget = _player.position + orbitOffset;
            Vector3 toOrbit     = orbitTarget - _spawnPoint;
            if (toOrbit.magnitude > patrolRadius - 1f)
                orbitTarget = _spawnPoint + toOrbit.normalized * (patrolRadius - 1f);
            MoveTowardsXZ(orbitTarget, moveSpeed);
            LookAtXZ(_player.position);
        }

        private void DoReturn()
        {
            MoveTowardsXZ(_spawnPoint, returnSpeed);
            LookAtXZ(_spawnPoint);
        }

        private void MoveTowardsXZ(Vector3 target, float speed)
        {
            Vector3 flat = new Vector3(target.x, transform.position.y, target.z);
            Vector3 dir  = flat - transform.position;
            if (dir.magnitude < 0.05f) return;
            Vector3 moveDir  = dir.normalized;
            float   moveDist = speed * Time.deltaTime;
            if (Physics.SphereCast(transform.position, collisionRadius, moveDir,
                    out RaycastHit hit, moveDist + stopDistance, _wallMask))
            {
                Vector3 slide = Vector3.ProjectOnPlane(moveDir, hit.normal);
                if (slide.magnitude > 0.01f &&
                    !Physics.SphereCast(transform.position, collisionRadius,
                        slide.normalized, out _, moveDist + stopDistance, _wallMask))
                    transform.position += slide.normalized * moveDist;
                return;
            }
            transform.position += moveDir * moveDist;
        }

        private void LookAtXZ(Vector3 target)
        {
            Vector3 dir = new Vector3(
                target.x - transform.position.x, 0f,
                target.z - transform.position.z);
            if (dir == Vector3.zero) return;
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                Quaternion.LookRotation(dir),
                Time.deltaTime * rotationSpeed);
        }

        private bool CheckLineOfSight()
        {
            if (_player == null) return false;
            Vector3 toPlayer = _player.position - transform.position;
            float   dist     = toPlayer.magnitude;
            if (dist > detectionRange) return false;
            if (Physics.Raycast(transform.position, toPlayer.normalized, dist, _obstacleMask))
                return false;
            return true;
        }*/
    }
}