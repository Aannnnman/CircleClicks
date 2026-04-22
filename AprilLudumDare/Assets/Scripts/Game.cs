using TMPro;
using UnityEngine;

public class Game : MonoBehaviour
{
    public static Game Instance;

    [SerializeField] private TextMeshProUGUI _scoreText;
    [SerializeField] private TextMeshProUGUI _bestText;
    [SerializeField] private GameObject _newRecordText;

    private int _score;
    private int _bestScore;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        _bestScore = PlayerPrefs.GetInt("BestScore", 0);

        _newRecordText.SetActive(false);
        UpdateUI();
    }

    public void AddScore(int value)
    {
        _score += value;

        if (_score > _bestScore)
        {
            _bestScore = _score;
            PlayerPrefs.SetInt("BestScore", _bestScore);

            _newRecordText.SetActive(true);
        }

        UpdateUI();
    }

    private void UpdateUI()
    {
        _scoreText.text = "Score: " + _score;
        _bestText.text = "Best: " + _bestScore;
    }
}
