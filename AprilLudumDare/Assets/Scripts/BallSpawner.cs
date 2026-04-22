using UnityEngine;

public class BallSpawner : MonoBehaviour
{
    [SerializeField] private Ball _ballPrefab;
    [SerializeField] private float _spawnRate;
    [SerializeField] private float _startSpawnRepeatTime;

    private float _screenHalfWidth;
    private float _screenHalfHeight;
    private Camera _camera;

    private void Start()
    {
        _camera = Camera.main;

        _screenHalfHeight = _camera.orthographicSize;
        _screenHalfWidth = _screenHalfHeight * _camera.aspect;

        InvokeRepeating(nameof(SpawnBall), _startSpawnRepeatTime, _spawnRate);
    }

    private void SpawnBall()
    {
        float x = Random.Range(-_screenHalfWidth, _screenHalfWidth);
        float y = Random.Range(-_screenHalfHeight, _screenHalfHeight);

        Vector2 position = new Vector2(x, y);

        Instantiate(_ballPrefab.gameObject, position, Quaternion.identity);
    }
}