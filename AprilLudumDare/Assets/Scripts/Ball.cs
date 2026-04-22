using UnityEngine;

public class Ball : MonoBehaviour
{
    [SerializeField] private float _maxScale;
    [SerializeField] private float _growSpeed;

    private Vector3 _startScale;
    private bool _isGrowing = true;

    private void Start()
    {
        _startScale = Vector3.zero;
        transform.localScale = _startScale;
    }

    private void Update()
    {
        if (_isGrowing)
        {
            transform.localScale += Vector3.one * _growSpeed * Time.deltaTime;

            if (transform.localScale.x >= _maxScale)
                _isGrowing = false;
        }
        else
        {
            transform.localScale -= Vector3.one * _growSpeed * Time.deltaTime;

            if (transform.localScale.x <= 0.1f)
                Destroy(gameObject);
        }
    }

    private void OnMouseDown()
    {
        Game.Instance.AddScore(1);
        Destroy(gameObject);
    }
}
