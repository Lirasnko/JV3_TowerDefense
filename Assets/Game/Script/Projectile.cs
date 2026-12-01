using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] private float _speed = 20f;

    private Enemy _target;
    private int _damage;

    public void Init(Enemy newTarget, int newDamage)
    {
        _target = newTarget;
        _damage = newDamage;
    }

    private void Update()
    {
        if (_target == null)
        {
            Destroy(gameObject);
            return;
        }

        Vector3 destination = _target.transform.position + Vector3.up * 0.5f;
        transform.position = Vector3.MoveTowards(transform.position, destination, _speed * Time.deltaTime);

        if (Vector3.Distance(transform.position, destination) < 0.2f)
        {
            _target.TakeDamage(_damage);
            Destroy(gameObject);
        }
    }
}
