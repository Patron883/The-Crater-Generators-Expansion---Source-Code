using UnityEngine;

namespace CraterGeneratorsMod.Mono.Drones
{
    public class GeneratorsDroneDamage : MonoBehaviour
    {/*
        [SerializeField] private float damageAmount      = 5f;
        [SerializeField] private float attackIntervalMin = 6f;
        [SerializeField] private float attackIntervalMax = 10f;
        [SerializeField] private float attackRange       = 1.0f;
        [SerializeField] private float dashSpeed         = 8f;

        private float               _attackTimer;
        private bool                _dashing;
        private bool                _damageDealt;
        private float               _dashSafetyTimer;
        private GeneratorsDroneEyeBlink  _eyeBlink;

        private void Start()
        {
            _eyeBlink = GetComponent<GeneratorsDroneEyeBlink>();
            ResetTimer();
        }

        private void Update()
        {
            if (Player.main == null) return;

            if (_dashing)
                DoDash();
            else
            {
                _attackTimer -= Time.deltaTime;
                if (_attackTimer <= 0f)
                {
                    _dashing     = true;
                    _damageDealt = false;
                    _eyeBlink?.SetAttacking(true);
                }
            }
        }

        private void DoDash()
        {
            if (Player.main == null) { EndDash(); return; }

            Vector3 targetPos = Player.main.transform.position;
            float   dist      = Vector3.Distance(transform.position, targetPos);

            Vector3 dir = new Vector3(
                targetPos.x - transform.position.x,
                0f,
                targetPos.z - transform.position.z).normalized;

            transform.position += dir * dashSpeed * Time.deltaTime;

            if (!_damageDealt && dist <= attackRange)
            {
                LiveMixin lm = Player.main.liveMixin;
                if (lm != null && lm.IsAlive())
                    lm.TakeDamage(damageAmount, transform.position, DamageType.Normal, null);

                _damageDealt = true;
                EndDash();
            }

            if (!_damageDealt)
            {
                _dashSafetyTimer += Time.deltaTime;
                if (_dashSafetyTimer > 2f) EndDash();
            }
        }

        private void EndDash()
        {
            _dashing         = false;
            _dashSafetyTimer = 0f;
            _eyeBlink?.SetAttacking(false);
            ResetTimer();
        }

        private void ResetTimer()
        {
            _attackTimer = Random.Range(attackIntervalMin, attackIntervalMax);
        }

        internal void SetPlayerInRange(bool inRange) { }*/
    }
}
