using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private List<ItemSO> startingItems;
    public static GameManager Instance { get; private set; }

    public Character Player { get; private set; }

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        SetData();
    }

    private void SetData()
    {
        Player = new Character("ELF", 117, 12, 20000, 35, 40, 25);

        foreach (var itemSO in startingItems)
        {
            Player.AddItem(itemSO);
        }

        UIManager.Instance.SetPlayer(Player);
        UIManager.Instance.RefreshStatus();
    }
}
