namespace TextLegend.Core.Items;

/// <summary>
/// 物品类
/// </summary>
public class Item
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public ItemType Type { get; set; }
    public ItemQuality Quality { get; set; }
    public EquipmentSlot Slot { get; set; }
    public int RequiredLevel { get; set; } = 1;

    // 战斗属性
    public int MinAttack { get; set; }
    public int MaxAttack { get; set; }
    public int MinDefense { get; set; }
    public int MaxDefense { get; set; }

    // 其他属性
    public int MaxHpBonus { get; set; }
    public int MaxMpBonus { get; set; }

    // 消耗品属性
    public int HealHp { get; set; }
    public int HealMp { get; set; }

    // 堆叠
    public int StackSize { get; set; } = 1;
    public int Count { get; set; } = 1;

    // 价格
    public int Price { get; set; } = 10;

    /// <summary>
    /// 获取名称（带品质颜色标记）
    /// </summary>
    public string GetName()
    {
        return Name;
    }

    /// <summary>
    /// 获取带颜色格式的名称（用于控制台显示）
    /// </summary>
    public (string name, ConsoleColor color) GetNameWithColor()
    {
        ConsoleColor color = Quality switch
        {
            ItemQuality.Common => ConsoleColor.Gray,
            ItemQuality.Uncommon => ConsoleColor.Green,
            ItemQuality.Rare => ConsoleColor.Cyan,
            ItemQuality.Epic => ConsoleColor.Magenta,
            ItemQuality.Legendary => ConsoleColor.Yellow,
            _ => ConsoleColor.White
        };

        string qualityPrefix = Quality switch
        {
            ItemQuality.Common => "[白]",
            ItemQuality.Uncommon => "[绿]",
            ItemQuality.Rare => "[蓝]",
            ItemQuality.Epic => "[紫]",
            ItemQuality.Legendary => "[橙]",
            _ => ""
        };

        return ($"{qualityPrefix} {Name}", color);
    }

    /// <summary>
    /// 获取详细信息
    /// </summary>
    public string GetDescription()
    {
        var sb = new System.Text.StringBuilder();
        sb.AppendLine($"========== {GetName()} ==========");
        sb.AppendLine($"类型: {Type.GetName()}");
        sb.AppendLine($"品质: {Quality.GetName()}");
        if (RequiredLevel > 1)
            sb.AppendLine($"需求等级: {RequiredLevel}");

        if (Type == ItemType.Weapon || Type == ItemType.Armour || Type == ItemType.Helmet)
        {
            if (MinAttack > 0 || MaxAttack > 0)
                sb.AppendLine($"攻击力: {MinAttack}-{MaxAttack}");
            if (MinDefense > 0 || MaxDefense > 0)
                sb.AppendLine($"防御力: {MinDefense}-{MaxDefense}");
            if (MaxHpBonus > 0)
                sb.AppendLine($"HP +{MaxHpBonus}");
            if (MaxMpBonus > 0)
                sb.AppendLine($"MP +{MaxMpBonus}");
        }

        if (Type == ItemType.Potion)
        {
            if (HealHp > 0)
                sb.AppendLine($"回复 HP: {HealHp}");
            if (HealMp > 0)
                sb.AppendLine($"回复 MP: {HealMp}");
        }

        sb.AppendLine($"价格: {Price} 金币");
        sb.AppendLine("==============================");
        return sb.ToString();
    }

    /// <summary>
    /// 使用物品
    /// </summary>
    public bool Use(Character character)
    {
        if (Type == ItemType.Potion)
        {
            if (HealHp > 0)
                character.Heal(HealHp);
            if (HealMp > 0)
                character.RestoreMp(HealMp);
            Count--;
            Console.WriteLine($"使用 {Name}: HP+{HealHp} MP+{HealMp}");
            return Count > 0;
        }

        return false;
    }

    /// <summary>
    /// 克隆物品
    /// </summary>
    public Item Clone()
    {
        return new Item
        {
            Id = Id,
            Name = Name,
            Type = Type,
            Quality = Quality,
            Slot = Slot,
            RequiredLevel = RequiredLevel,
            MinAttack = MinAttack,
            MaxAttack = MaxAttack,
            MinDefense = MinDefense,
            MaxDefense = MaxDefense,
            MaxHpBonus = MaxHpBonus,
            MaxMpBonus = MaxMpBonus,
            HealHp = HealHp,
            HealMp = HealMp,
            StackSize = StackSize,
            Count = Count,
            Price = Price
        };
    }
}

/// <summary>
/// 物品类型枚举
/// </summary>
public enum ItemType
{
    Weapon,   // 武器
    Armour,   // 盔甲
    Helmet,   // 头盔
    Necklace, // 项链
    Ring,     // 戒指
    Potion,   // 药水
    Material, // 材料
    Misc      // 杂项
}

/// <summary>
/// 物品品质枚举
/// </summary>
public enum ItemQuality
{
    Common,    // 普通（白）
    Uncommon,  // 优秀（绿）
    Rare,      // 精良（蓝）
    Epic,      // 史诗（紫）
    Legendary  // 传说（橙）
}

/// <summary>
/// 物品类型扩展方法
/// </summary>
public static class ItemTypeExtensions
{
    public static string GetName(this ItemType type)
    {
        return type switch
        {
            ItemType.Weapon => "武器",
            ItemType.Armour => "盔甲",
            ItemType.Helmet => "头盔",
            ItemType.Necklace => "项链",
            ItemType.Ring => "戒指",
            ItemType.Potion => "消耗品",
            ItemType.Material => "材料",
            ItemType.Misc => "杂项",
            _ => "未知"
        };
    }
}

/// <summary>
/// 物品品质扩展方法
/// </summary>
public static class ItemQualityExtensions
{
    public static string GetName(this ItemQuality quality)
    {
        return quality switch
        {
            ItemQuality.Common => "普通",
            ItemQuality.Uncommon => "优秀",
            ItemQuality.Rare => "精良",
            ItemQuality.Epic => "史诗",
            ItemQuality.Legendary => "传说",
            _ => "未知"
        };
    }

    public static double GetMultiplier(this ItemQuality quality)
    {
        return quality switch
        {
            ItemQuality.Common => 1.0,
            ItemQuality.Uncommon => 1.3,
            ItemQuality.Rare => 1.6,
            ItemQuality.Epic => 2.0,
            ItemQuality.Legendary => 2.5,
            _ => 1.0
        };
    }
}
