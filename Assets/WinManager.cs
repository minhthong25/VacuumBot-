using UnityEngine;
using TMPro;

public class WinManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI winText;

    private int totalCollectibles;

    private void Start()
    {
        GameObject[] candies = GameObject.FindGameObjectsWithTag("Candy");
        totalCollectibles = candies.Length;
        winText.gameObject.SetActive(false);
    }

    public void CandyCollected()
    {
        totalCollectibles--;

        if (totalCollectibles <= 0)
        {
            winText.gameObject.SetActive(true);
        }
    }
}
