using TextLegend.Core.Items;

namespace TextLegend.Core.Combat;

/// <summary>
/// 怪物类
/// </summary>
public class Monster
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public int Level { get; set; }
    public int CurrentHp { get; set; }
    public int MaxHp { get; set; }
    public int MinAttack { get; set; }
    public int MaxAttack { get; set; }
    public int MinDefense { get; set; }
    public int MaxDefense { get; set; }
    public int AttackSpeed { get; set; } = 2000;
    public int X { get; set; }
    public int Y { get; set; }
    public bool IsAlive => CurrentHp > 0;

    // 掉落
    public int ExpReward { get; set; }
    public int GoldReward { get; set; }
    public List<Items.Item>? DropItems { get; set; }

    /// <summary>
    /// 受到伤害
    /// </summary>
    public void TakeDamage(int damage)
    {
        int actualDamage = Math.Max(1, damage - MaxDefense / 2);
        CurrentHp = Math.Max(0, CurrentHp - actualDamage);
    }

    /// <summary>
    /// 攻击角色
    /// </summary>
    public int Attack(Character character)
    {
        int damage = Random.Shared.Next(MinAttack, MaxAttack + 1);
        character.TakeDamage(damage);
        return damage;
    }

    /// <summary>
    /// 获取描述
    /// </summary>
    public string GetDescription()
    {
        return $"[{Name}] Lv.{Level} HP:{CurrentHp}/{MaxHp} 攻:{MinAttack}-{MaxAttack} 防:{MinDefense}-{MaxDefense}";
    }
}

/// <summary>
/// 怪物生成器
/// </summary>
public static class MonsterSpawner
{
    private static int _nextId = 1;

    public static Monster Spawn(int level)
    {
        var templates = new List<MonsterTemplate>
        {
            new() { Name = "鸡", BaseHp = 20, BaseAttack = 2, BaseDefense = 0, MinLevel = 1, MaxLevel = 5 },
            new() { Name = "鹿", BaseHp = 30, BaseAttack = 3, BaseDefense = 1, MinLevel = 1, MaxLevel = 8 },
            new() { Name = "狼", BaseHp = 50, BaseAttack = 5, BaseDefense = 2, MinLevel = 5, MaxLevel = 12 },
            new() { Name = "僵尸", BaseHp = 80, BaseAttack = 8, BaseDefense = 3, MinLevel = 10, MaxLevel = 18 },
            new() { Name = "骷髅战士", BaseHp = 120, BaseAttack = 12, BaseDefense = 5, MinLevel = 15, MaxLevel = 25 },
            new() { Name = "白野猪", BaseHp = 200, BaseAttack = 15, BaseDefense = 8, MinLevel = 20, MaxLevel = 30 },
            new() { Name = "祖玛卫士", BaseHp = 350, BaseAttack = 25, BaseDefense = 12, MinLevel = 25, MaxLevel = 50 },
        };

        // 找出适合当前等级的所有怪物
        var suitableMonsters = templates.Where(t => level >= t.MinLevel && level <= t.MaxLevel).ToList();

        // 如果没有合适的，选择最接近的
        if (suitableMonsters.Count == 0)
        {
            suitableMonsters = templates.Where(t => t.MinLevel <= level + 5).ToList();
            if (suitableMonsters.Count == 0)
                suitableMonsters = new List<MonsterTemplate> { templates[0] };
        }

        // 随机选择一个合适的怪物
        var template = suitableMonsters[Random.Shared.Next(suitableMonsters.Count)];

        float levelMultiplier = 1 + (level - template.MinLevel) * 0.1f;

        return new Monster
        {
            Id = _nextId++,
            Name = template.Name,
            Level = level,
            MaxHp = (int)(template.BaseHp * levelMultiplier),
            CurrentHp = (int)(template.BaseHp * levelMultiplier),
            MinAttack = (int)(template.BaseAttack * levelMultiplier),
            MaxAttack = (int)(template.BaseAttack * 1.5 * levelMultiplier),
            MinDefense = (int)(template.BaseDefense * levelMultiplier),
            MaxDefense = (int)(template.BaseDefense * 1.5 * levelMultiplier),
            ExpReward = (int)(10 * Math.Pow(1.1, level)),
            GoldReward = Random.Shared.Next(1, 5) * level,
            DropItems = GenerateDrops(level)
        };
    }

    private static List<Items.Item>? GenerateDrops(int level)
    {
        var drops = new List<Items.Item>();

        // 30%概率掉落物品
        if (Random.Shared.Next(100) < 30)
        {
            var item = GenerateRandomItem(level);
            if (item != null)
                drops.Add(item);
        }

        return drops.Count > 0 ? drops : null;
    }

    private static Items.Item? GenerateRandomItem(int level)
    {
        var types = new[] { Items.ItemType.Weapon, Items.ItemType.Armour, Items.ItemType.Helmet, Items.ItemType.Potion };
        var type = types[Random.Shared.Next(types.Length)];
        var quality = Random.Shared.Next(100) switch
        {
            < 50 => Items.ItemQuality.Common,
            < 80 => Items.ItemQuality.Uncommon,
            < 95 => Items.ItemQuality.Rare,
            < 99 => Items.ItemQuality.Epic,
            _ => Items.ItemQuality.Legendary
        };

        double qualityMult = quality.GetMultiplier();

        return type switch
        {
            Items.ItemType.Weapon => new Items.Item
            {
                Id = Random.Shared.Next(),
                Name = GetWeaponName(),
                Type = Items.ItemType.Weapon,
                Quality = quality,
                Slot = Items.EquipmentSlot.Weapon,
                RequiredLevel = Math.Max(1, level - 3),
                MinAttack = (int)(5 * qualityMult),
                MaxAttack = (int)(10 * qualityMult),
                Price = level * 10
            },
            Items.ItemType.Armour => new Items.Item
            {
                Id = Random.Shared.Next(),
                Name = "布甲",
                Type = Items.ItemType.Armour,
                Quality = quality,
                Slot = Items.EquipmentSlot.Armour,
                RequiredLevel = Math.Max(1, level - 3),
                MinDefense = (int)(3 * qualityMult),
                MaxDefense = (int)(6 * qualityMult),
                MaxHpBonus = (int)(10 * qualityMult),
                Price = level * 8
            },
            Items.ItemType.Potion => new Items.Item
            {
                Id = Random.Shared.Next(),
                Name = "金创药",
                Type = Items.ItemType.Potion,
                Quality = Items.ItemQuality.Common,
                HealHp = 50 + level * 10,
                StackSize = 10,
                Count = Random.Shared.Next(1, 6),
                Price = 10
            },
            _ => null
        };
    }

    private static string GetWeaponName()
    {
        string[] names = { "木剑", "铁剑", "钢剑", "银剑", "黄金剑", "屠龙刀" };
        return names[Random.Shared.Next(names.Length)];
    }

    private record MonsterTemplate
    {
        public string Name { get; init; } = "";
        public int BaseHp { get; init; }
        public int BaseAttack { get; init; }
        public int BaseDefense { get; init; }
        public int MinLevel { get; init; }
        public int MaxLevel { get; init; }
    }
}
