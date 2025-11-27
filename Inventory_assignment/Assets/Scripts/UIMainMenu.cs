using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIMainMenu : MonoBehaviour
{
    [SerializeField] private Button statusBtn;
    [SerializeField] private Button inventoryBtn;

    private void Start()
    {
        statusBtn.onClick.AddListener(() => UIManager.Instance.OpenStatus());
        inventoryBtn.onClick.AddListener(() => UIManager.Instance.OpenInventory());
    }
}
