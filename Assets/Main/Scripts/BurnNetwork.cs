using Mirror;
using UnityEngine;

public class BurnNetwork : NetworkBehaviour
{
    [SerializeField] private GameTileNetwork _tile;

    private float _elapsedBurnTime = 0;
    private float _burnCooldown = 1;

    private GamePlayerNetwork _target = null;

    private void Start()
    {

    }

    private void Update()
    {
        if (isServer)
        {
            if (_elapsedBurnTime >= _burnCooldown)
            {
                _elapsedBurnTime = 0;
                if (_target != null && _tile.IsBurning())
                {
                    _target.ApplyBurn();
                }
            }

            _elapsedBurnTime += Time.deltaTime;
        }
    }

    [Server]
    private void OnTriggerEnter(Collider other)
    {
        GamePlayerNetwork p;
        p = other.GetComponent<GamePlayerNetwork>();

        if (p != null)
        {
            _target = p;
        }


    }

    [Server]
    private void OnTriggerStay(Collider other)
    {
        if (_tile.IsBurning())
        {
            BarricadeNetwork b;
            b = other.GetComponent<BarricadeNetwork>();
            if (b != null)
            {
                b.ApplyDamage(100000);
            }

            MoneyMakerNetwork m;
            m = other.GetComponent<MoneyMakerNetwork>();
            if (m != null)
            {
                m.ApplyDamage(250, null);
                m.ApplyDamage(250, null);
                m.ApplyDamage(250, null);
            }
        }
    }

    [Server]
    private void OnTriggerExit(Collider other)
    {
        GamePlayerNetwork p;
        p = other.GetComponent<GamePlayerNetwork>();

        if (p != null)
        {
            _target = null;
        }
    }
}
