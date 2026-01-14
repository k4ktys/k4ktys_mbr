using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField] private Camera _camera;

    private float _dragSpeed = 2.5f;
    private float _scrollSpeed = 50f;
    private Vector3 _lastMousePosition;

    private Transform _target = null;

    private bool _cameraMoving = false;

    private void Update()
    {
        if (_target != null && _cameraMoving == false)
        {
            _camera.transform.position = Vector3.Lerp(_camera.transform.position, new Vector3(_target.position.x, _camera.transform.position.y, _target.transform.position.z - 1.5f), Time.deltaTime * 5f);
        }  

        if (Input.GetMouseButtonDown(0))
        {
            _lastMousePosition = Input.mousePosition;
            _cameraMoving = true;
        }

        if (Input.GetMouseButtonUp(0))
        {
            _cameraMoving = false;
        }

        if (Input.GetMouseButton(0))
        {
            Vector3 delta = Input.mousePosition - _lastMousePosition;
            Vector3 move = new Vector3(-delta.x * _dragSpeed * Time.deltaTime, 0, -delta.y * _dragSpeed * Time.deltaTime);
            _camera.transform.Translate(move, Space.World);
            _lastMousePosition = Input.mousePosition;
        }

        if (Input.mouseScrollDelta.y != 0)
        {
            float scrollAmount = Input.mouseScrollDelta.y * _scrollSpeed * Time.deltaTime;
            _camera.transform.Translate(0, -scrollAmount, 0, Space.World);

            _camera.transform.position = new Vector3(
                _camera.transform.position.x,
                Mathf.Clamp(_camera.transform.position.y, 3f, 11.5f),
                _camera.transform.position.z
            );
        }
    }

    public void SetTarget(Transform target)
    {
        _target = target;
    }
}
