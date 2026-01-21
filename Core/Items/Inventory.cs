namespace TextLegend.Core.Items;

/// <summary>
/// 背包类
/// </summary>
public class Inventory
{
    private readonly Item?[] _items;

    public int Capacity { get; }
    public int Count => _items.Count(i => i != null);

    public Inventory(int capacity = 40)
    {
        Capacity = capacity;
        _items = new Item?[capacity];
    }

    /// <summary>
    /// 添加物品
    /// </summary>
    public bool AddItem(Item item)
    {
        // 尝试堆叠
        if (item.StackSize > 1)
        {
            for (int i = 0; i < _items.Length; i++)
            {
                if (_items[i]?.Id == item.Id && _items[i].Count < _items[i].StackSize)
                {
                    int canAdd = Math.Min(item.Count, _items[i].StackSize - _items[i].Count);
                    _items[i].Count += canAdd;
                    item.Count -= canAdd;
                    if (item.Count <= 0)
                        return true;
                }
            }
        }

        // 寻找空位
        for (int i = 0; i < _items.Length; i++)
        {
            if (_items[i] == null)
            {
                _items[i] = item;
                return true;
            }
        }

        Console.WriteLine("背包已满！");
        return false;
    }

    /// <summary>
    /// 移除物品
    /// </summary>
    public bool RemoveItem(int index, int count = 1)
    {
        if (index < 0 || index >= _items.Length)
            return false;

        if (_items[index] == null)
            return false;

        _items[index].Count -= count;
        if (_items[index].Count <= 0)
        {
            _items[index] = null;
        }

        return true;
    }

    /// <summary>
    /// 获取物品
    /// </summary>
    public Item? GetItem(int index)
    {
        if (index < 0 || index >= _items.Length)
            return null;
        return _items[index];
    }

    /// <summary>
    /// 使用物品
    /// </summary>
    public bool UseItem(int index, Character character)
    {
        var item = GetItem(index);
        if (item == null)
        {
            Console.WriteLine("该位置没有物品");
            return false;
        }

        bool keep = item.Use(character);
        if (!keep)
        {
            _items[index] = null;
        }

        return true;
    }

    /// <summary>
    /// 装备物品
    /// </summary>
    public bool EquipItem(int index, Character character)
    {
        var item = GetItem(index);
        if (item == null)
        {
            Console.WriteLine("该位置没有物品");
            return false;
        }

        if (item.Type != ItemType.Weapon && item.Type != ItemType.Armour &&
            item.Type != ItemType.Helmet && item.Type != ItemType.Necklace &&
            item.Type != ItemType.Ring)
        {
            Console.WriteLine("该物品不能装备");
            return false;
        }

        if (character.Equipment.EquipItem(item, character))
        {
            _items[index] = null;
            Console.WriteLine($"装备了 {item.GetName()}");
            return true;
        }

        return false;
    }

    /// <summary>
    /// 获取背包描述
    /// </summary>
    public string GetDescription()
    {
        var sb = new System.Text.StringBuilder();
        sb.AppendLine($"======= 背包 ({Count}/{Capacity}) =======");

        for (int i = 0; i < _items.Length; i++)
        {
            if (_items[i] != null)
            {
                string countStr = _items[i].Count > 1 ? $" x{_items[i].Count}" : "";
                sb.AppendLine($"[{i + 1:D2}] {_items[i].GetName()}{countStr}");
            }
        }

        sb.AppendLine("===================================");
        return sb.ToString();
    }
}
