using Mirror;
using UnityEngine;

public class ShootProjectile : NetworkBehaviour
{
    private float _velocity = 7.5f;
    private float _traveled = 0;
    private float _maxDistance = 50;
    private Vector3 _lastPosition;

    private int _damage = -1;

    private int _crit = 0;

    private NetworkConnectionToClient _owner;

    private Vector3 _size = Vector3.one * 0.1f;

    public override void OnStartServer()
    {

    }

    private void Start()
    {

    }

    private void FixedUpdate()
    {
        transform.position += transform.forward * _velocity * Time.deltaTime;

        if (isServer)
        {
            Vector3 newPos = transform.position;
            _lastPosition = newPos;


            if (_traveled >= _maxDistance)
            {
                DestroySelf();
            }
        }
    }

    [ServerCallback]
    private void OnTriggerEnter(Collider other)
    {
        int damage = _damage;

        if (Random.Range(0, 100) < _crit || _crit == 100)
        {
            damage *= 2;
        }

        var hitTarget = other.GetComponent<GamePlayerNetwork>();
        if (hitTarget != null)
        {
            if (hitTarget.netIdentity.connectionToClient != _owner)
            {
                hitTarget.ApplyDamage(damage);
                DestroySelf();
            }
        }

        var hitTree = other.GetComponent<GameTreeNetwork>();
        if (hitTree != null)
        {
            hitTree.ApplyDamage(_owner);
            DestroySelf();
        }

        var hitBarricade = other.GetComponent<BarricadeNetwork>();
        if (hitBarricade != null)
        {
            hitBarricade.ApplyDamage(damage);
            DestroySelf();
        }

        var hitMoneyMaker = other.GetComponent<MoneyMakerNetwork>();
        if (hitMoneyMaker != null)
        {
            hitMoneyMaker.ApplyDamage(1, _owner);
            DestroySelf();
        }
    }

    [Server]
    public void Initialize(int damage, NetworkConnectionToClient owner, int crit)
    {
        _damage = damage;
        _owner = owner;
        _crit = crit;
    }

    [Server]
    private void DestroySelf()
    {
        NetworkServer.Destroy(gameObject);
    }
}
