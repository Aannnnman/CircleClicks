using TMPro;
using UnityEngine;

public class Record : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _bestText;

    private void Start()
    {
        int best = PlayerPrefs.GetInt("BestScore", 0);
        _bestText.text = "Best: " + best;
    }
}
