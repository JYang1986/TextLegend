namespace TextLegend.Core.Items;

/// <summary>
/// 装备类
/// </summary>
public class Equipment
{
    public Item? Weapon { get; set; }
    public Item? Armour { get; set; }
    public Item? Helmet { get; set; }
    public Item? Necklace { get; set; }
    public Item? Ring1 { get; set; }
    public Item? Ring2 { get; set; }

    /// <summary>
    /// 装备物品
    /// </summary>
    public bool EquipItem(Item item, Character character)
    {
        // 检查等级要求
        if (character.Level < item.RequiredLevel)
        {
            Console.WriteLine($"等级不足！需要 {item.RequiredLevel} 级");
            return false;
        }

        // 卸下旧装备
        Item? oldItem = null;
        switch (item.Slot)
        {
            case EquipmentSlot.Weapon:
                oldItem = Weapon;
                Weapon = item;
                break;
            case EquipmentSlot.Armour:
                oldItem = Armour;
                Armour = item;
                break;
            case EquipmentSlot.Helmet:
                oldItem = Helmet;
                Helmet = item;
                break;
            case EquipmentSlot.Necklace:
                oldItem = Necklace;
                Necklace = item;
                break;
            case EquipmentSlot.Ring:
                if (Ring1 == null)
                {
                    Ring1 = item;
                }
                else if (Ring2 == null)
                {
                    Ring2 = item;
                }
                else
                {
                    oldItem = Ring2;
                    Ring2 = item;
                }
                break;
        }

        // 将旧装备放回背包
        if (oldItem != null)
        {
            character.Inventory.AddItem(oldItem);
        }

        return true;
    }

    /// <summary>
    /// 获取所有装备
    /// </summary>
    public List<Item> GetAllEquipment()
    {
        var list = new List<Item>();
        if (Weapon != null) list.Add(Weapon);
        if (Armour != null) list.Add(Armour);
        if (Helmet != null) list.Add(Helmet);
        if (Necklace != null) list.Add(Necklace);
        if (Ring1 != null) list.Add(Ring1);
        if (Ring2 != null) list.Add(Ring2);
        return list;
    }

    /// <summary>
    /// 获取装备描述
    /// </summary>
    public string GetDescription()
    {
        var sb = new System.Text.StringBuilder();
        sb.AppendLine("======= 当前装备 =======");

        sb.AppendLine($"[武器] {Weapon?.GetName() ?? "无"}");
        sb.AppendLine($"[盔甲] {Armour?.GetName() ?? "无"}");
        sb.AppendLine($"[头盔] {Helmet?.GetName() ?? "无"}");
        sb.AppendLine($"[项链] {Necklace?.GetName() ?? "无"}");
        sb.AppendLine($"[戒指] {Ring1?.GetName() ?? "无"}");
        sb.AppendLine($"[戒指] {Ring2?.GetName() ?? "无"}");

        sb.AppendLine("========================");
        return sb.ToString();
    }

    /// <summary>
    /// 显示装备（带颜色）
    /// </summary>
    public void DisplayWithColor()
    {
        Console.WriteLine("======= 当前装备 =======");

        DisplayEquipmentSlot("武器", Weapon);
        DisplayEquipmentSlot("盔甲", Armour);
        DisplayEquipmentSlot("头盔", Helmet);
        DisplayEquipmentSlot("项链", Necklace);
        DisplayEquipmentSlot("戒指", Ring1);
        DisplayEquipmentSlot("戒指", Ring2);

        Console.ResetColor();
        Console.WriteLine("========================");
    }

    private void DisplayEquipmentSlot(string slotName, Item? item)
    {
        Console.Write($"[{slotName}] ");
        if (item != null)
        {
            var (name, color) = item.GetNameWithColor();
            Console.ForegroundColor = color;
            Console.WriteLine(name);
            Console.ResetColor();
        }
        else
        {
            Console.WriteLine("无");
        }
    }
}

/// <summary>
/// 装备位枚举
/// </summary>
public enum EquipmentSlot
{
    Weapon,
    Armour,
    Helmet,
    Necklace,
    Ring
}
