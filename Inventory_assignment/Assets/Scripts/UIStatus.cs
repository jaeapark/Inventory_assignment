using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class UIStatus : MonoBehaviour
{
    [SerializeField] private TMP_Text atkText;
    [SerializeField] private TMP_Text defText;
    [SerializeField] private TMP_Text staText;

    [SerializeField] private Button backBtn;

    private void Start()
    {
        backBtn.onClick.AddListener(() => UIManager.Instance.OpenMainMenu());
    }

    public void SetPlayer(Character player)
    {
        RefreshStatusUI(player);
    }

    public void RefreshStatusUI(Character player)
    {
        atkText.text = player.GetTotalAtk().ToString();
        defText.text = player.GetTotalDef().ToString();
        staText.text = player.Sta.ToString();
    }
}
