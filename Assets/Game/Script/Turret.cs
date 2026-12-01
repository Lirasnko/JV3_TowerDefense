using System;
using UnityEngine;

public class Turret : MonoBehaviour
{
    [Header("Boutique")]
    [SerializeField] private string _turrenName = "Tourelle";
    [SerializeField] private int _cost = 50;
    
    [Header("Tir")]
    [SerializeField] private float _range = 5f;
    [SerializeField] private float _fireRate = 2f;
    [SerializeField] private int _damage = 2;
    [SerializeField] private GameObject _projectilePrefab;
    
    [Header("Rotation")]
    [SerializeField] private Transform _head;
    [SerializeField] private float _turnSpeed = 8f;
    [SerializeField] private float _angleOffset = 0f;

    private Enemy _target;
    private float _fireCountdown = 0f;

    public string GetName()
    {
        return _turrenName;
    }
    public int GetCost()
    {
        return _cost;
    }

    private void Update()
    {
        FindTarget();
        
        if (_target == null) return;

        Aim();
        
        _fireCountdown -= Time.deltaTime;
        if (_fireCountdown <= 0f)
        {
            Shoot();
            _fireCountdown = 1f / _fireRate;
        }
    }

    private void FindTarget()
    {
        _target = null;
        Collider[] colliders = Physics.OverlapSphere(transform.position, _range);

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
}
