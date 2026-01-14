using UnityEngine;

public class GameEvent : MonoBehaviour
{
    private float _timeToDestroy = 5f;
    private float _elapsedTime = 0f;

    private void Update()
    {
        if (_elapsedTime >= _timeToDestroy)
        {
            Destroy(gameObject);
        }

        _elapsedTime += Time.deltaTime;
    }
}
