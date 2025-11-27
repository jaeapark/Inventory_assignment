using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UISlot : MonoBehaviour
{
    [SerializeField] private Image icon;
    [SerializeField] private GameObject equippedMark;

    private Item item;
    private UIInventory parentInventory;

    public void Init(Item newItem, UIInventory inventory)
    {
        item = newItem;
        parentInventory = inventory;
        RefreshUI();
    }

    public void RefreshUI()
    {
        icon.sprite = item.data.icon;

        equippedMark.SetActive(item.isEquipped);
    }

    public void OnClickSlot()
    {
        var player = GameManager.Instance.Player;

        if (item.isEquipped)
            player.UnEquip(item);
        else
            player.Equip(item);

        parentInventory.RefreshInventoryUI();
        UIManager.Instance.RefreshStatus();
    }
}
