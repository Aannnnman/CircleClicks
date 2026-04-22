using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TimerWithMenuLoad : MonoBehaviour
{
    [SerializeField] private float _duration;
    [SerializeField] private TextMeshProUGUI _timerText;

    private float _timeLeft;

    private void Start()
    {
        _timeLeft = _duration;
    }

    private void Update()
    {
        _timeLeft -= Time.deltaTime;

        if (_timeLeft <= 0)
        {
            _timeLeft = 0;
            EndGame();
        }

        UpdateUI();
    }

    private void UpdateUI()
    {
        _timerText.text = "Time: " + Mathf.Ceil(_timeLeft).ToString();
    }

    private void EndGame()
    {
        SceneManager.LoadScene("Menu");
    }
}
