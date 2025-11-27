using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    [SerializeField] private UIMainMenu uiMain;
    [SerializeField] private UIStatus uiStatus;
    [SerializeField] private UIInventory uiInventory;
    [SerializeField] private GoldUI goldUI;
    [SerializeField] private HUDLeftPanel hudLeftPanel;
    private void Awake()
    {
        Instance = this;
    }

    public void OpenMainMenu()
    {
        uiMain.gameObject.SetActive(true);
        uiStatus.gameObject.SetActive(false);
        uiInventory.gameObject.SetActive(false);
    }

    public void OpenStatus()
    {
        uiMain.gameObject.SetActive(false);
        uiStatus.gameObject.SetActive(true);
        uiInventory.gameObject.SetActive(false);
    }

    public void OpenInventory()
    {
        uiMain.gameObject.SetActive(false);
        uiStatus.gameObject.SetActive(false);
        uiInventory.gameObject.SetActive(true);
    }

    public void SetPlayer(Character player)
    {
        hudLeftPanel.SetPlayer(player);
        goldUI.RefreshGold(player.Gold);
        uiStatus.SetPlayer(player);
    }

    public void RefreshStatus()
    {
        uiStatus.RefreshStatusUI(GameManager.Instance.Player);
    }

}
