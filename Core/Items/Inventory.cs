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
        // 尝试堆叠（对于相同名称和类型的物品进行堆叠）
        if (item.StackSize > 1)
        {
            for (int i = 0; i < _items.Length; i++)
            {
                var existingItem = _items[i];
                if (existingItem != null &&
                    existingItem.Name == item.Name &&
                    existingItem.Type == item.Type &&
                    existingItem.Quality == item.Quality &&
                    existingItem.Count < existingItem.StackSize)
                {
                    int canAdd = Math.Min(item.Count, existingItem.StackSize - existingItem.Count);
                    existingItem.Count += canAdd;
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

        var item = _items[index];
        if (item == null)
            return false;

        item.Count -= count;
        if (item.Count <= 0)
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
            var item = _items[i];
            if (item != null)
            {
                string countStr = item.Count > 1 ? $" x{item.Count}" : "";
                var (name, _) = item.GetNameWithColor();
                sb.AppendLine($"[{i + 1:D2}] {name}{countStr}");
            }
        }

        sb.AppendLine("===================================");
        return sb.ToString();
    }

    /// <summary>
    /// 显示背包（带颜色）
    /// </summary>
    public void DisplayWithColor()
    {
        Console.WriteLine($"======= 背包 ({Count}/{Capacity}) =======");

        for (int i = 0; i < _items.Length; i++)
        {
            var item = _items[i];
            if (item != null)
            {
                string countStr = item.Count > 1 ? $" x{item.Count}" : "";
                var (name, color) = item.GetNameWithColor();

                Console.ForegroundColor = color;
                Console.WriteLine($"[{i + 1:D2}] {name}{countStr}");
            }
        }

        Console.ResetColor();
        Console.WriteLine("===================================");
    }
}
