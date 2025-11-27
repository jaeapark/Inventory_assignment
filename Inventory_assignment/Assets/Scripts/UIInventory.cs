using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class UIInventory : MonoBehaviour
{
    [SerializeField] private UISlot slotPrefab;
    [SerializeField] private Transform slotParent;
    [SerializeField] private Button backBtn;

    private List<UISlot> slotList = new List<UISlot>();

    private void Start()
    {
        backBtn.onClick.AddListener(() => UIManager.Instance.OpenMainMenu());
        InitInventoryUI();
    }

    public void InitInventoryUI()
    {
        foreach (Transform child in slotParent)
            Destroy(child.gameObject);

        slotList.Clear();

        var inventory = GameManager.Instance.Player.Inventory;

        foreach (var item in inventory)
        {
            var slot = Instantiate(slotPrefab, slotParent);
            slot.Init(item, this);
            slotList.Add(slot);
        }
    }

    public void RefreshInventoryUI()
    {
        foreach (var slot in slotList)
            slot.RefreshUI();
    }
}
