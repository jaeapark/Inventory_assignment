using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class Character
{
    public string Id { get; private set; }
    public int Level { get; private set; }
    public int Hp { get; private set; }
    public int MaxHp { get; private set; }
    public int Gold { get; private set; }

    public int Atk { get; private set; }
    public int Def { get; private set; }
    public int Sta { get; private set; }

    public List<Item> Inventory { get; private set; }

    public Character(string id, int level, int maxHp, int gold, int atk, int def, int sta)
    {
        Id = id;
        Level = level;
        MaxHp = maxHp;
        Hp = maxHp;
        Gold = gold;

        Atk = atk;
        Def = def;
        Sta = sta;

        Inventory = new List<Item>();
    }

    public void AddItem(ItemSO itemData)
    {
        Inventory.Add(new Item(itemData));
    }

    public void Equip(Item item)
    {
        if (!item.data.isEquipable)
            return;

        item.isEquipped = true;
    }

    public void UnEquip(Item item)
    {
        item.isEquipped = false;
    }

    public int GetTotalAtk()
    {
        int total = Atk;
        foreach (var item in Inventory)
        {
            if (item.isEquipped)
                total += item.data.atkBonus;
        }
        return total;
    }

    public int GetTotalDef()
    {
        int total = Def;
        foreach (var item in Inventory)
        {
            if (item.isEquipped)
                total += item.data.defBonus;
        }
        return total;
    }
}
