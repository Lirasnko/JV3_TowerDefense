using System;
using UnityEngine;

public class Turret : MonoBehaviour
{
    [Header("Rotation")]
    [SerializeField] private Transform _head;
    [SerializeField] private float _turnSpeed = 8f;
    [SerializeField] private float _angleOffset = 0f;

    private TurretLevelData _data;
    private Enemy _target;
    private float _fireCountdown = 0f;

    public void Init(TurretLevelData newData)
    {
        _data = newData;
    }
    private void Update()
    {
        if (_data == null) return;
        
        FindTarget();
        
        if (_target == null) return;

        Aim();
        
        _fireCountdown -= Time.deltaTime;
        if (_fireCountdown <= 0f)
        {
            Shoot();
            _fireCountdown = 1f / _data.GetFireRate();
        }
    }

    private void FindTarget()
    {
        _target = null;
        Collider[] colliders = Physics.OverlapSphere(transform.position, _data.GetRange());

        foreach (Collider col in colliders)
        {
            Enemy enemy = col.GetComponent<Enemy>();
            if (enemy != null)
            {
                _target = enemy;
                return;
            }
        }
    }

    private void Aim()
    {
        if (_head == null) return;
        
        Vector3 direction = _target.transform.position - _head.position;
        direction.y = 0f;
        
        Quaternion targetRotation = Quaternion.LookRotation(direction) *  Quaternion.Euler(0f, _angleOffset, 0f);
        _head.rotation = Quaternion.Slerp(_head.rotation, targetRotation, _turnSpeed * Time.deltaTime);
    }
    
    private void Shoot()
    {
        if (_data.GetProjectilePrefab() == null)
        {
            _target.TakeDamage(_data.GetDamage());
            return;
        }
        
        Vector3 start = transform.position + Vector3.up;
        if (_head != null)
        {
            start = _head.position;
        }
        
        GameObject bullet = Instantiate(_data.GetProjectilePrefab(), start, Quaternion.identity);
        Projectile projectile = bullet.GetComponent<Projectile>();
        projectile.Init(_target, _data.GetDamage());
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, _data.GetRange());
    }
}
