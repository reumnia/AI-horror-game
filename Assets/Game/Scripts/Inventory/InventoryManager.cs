using UnityEngine;
using System.Collections.Generic;

public class InventoryManager : MonoBehaviour
{
    public List<ItemData> _item = new List<ItemData>();
    public List<ItemData> Items => _item;
    public void AddItem(ItemData item)
    {
        Items.Add(item);
    }

    public bool CheckItemExists(string id)
    {
        bool isExists = Items.Exists(itemData => string.Equals(itemData.ID, id));
        return isExists;
    }

    public void RemoveItem(ItemData item)
    {
        Items.Remove(item);
    }
}
