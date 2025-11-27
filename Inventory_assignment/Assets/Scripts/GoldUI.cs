using UnityEngine;
using TMPro;

public class GoldUI : MonoBehaviour
{
    [SerializeField] private TMP_Text goldText;

    public void RefreshGold(int gold)
    {
        goldText.text = $"{gold:N0} G";
    }
}
