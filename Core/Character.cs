namespace TextLegend.Core;

/// <summary>
/// 角色类
/// </summary>
public class Character
{
    // 基本信息
    public string Name { get; set; } = "勇者";
    public CharacterClass Class { get; set; }
    public int Level { get; set; } = 1;
    public long Experience { get; set; } = 0;
    public int MaxExperience => GetExpForLevel(Level + 1);

    // 位置信息
    public int X { get; set; } = 0;
    public int Y { get; set; } = 0;
    public string MapName { get; set; } = "比奇城";

    // 战斗属性
    public int CurrentHp { get; set; }
    public int MaxHp { get; set; }
    public int CurrentMp { get; set; }
    public int MaxMp { get; set; }

    // 主属性
    public int Strength { get; set; }     // 力量
    public int Intelligence { get; set; } // 智力
    public int Agility { get; set; }      // 敏捷
    public int Luck { get; set; }         // 幸运

    // 战斗属性（计算值）
    public int MinAttack => CalculateMinAttack();
    public int MaxAttack => CalculateMaxAttack();
    public int MinDefense => CalculateMinDefense();
    public int MaxDefense => CalculateMaxDefense();
    public int AttackSpeed => CalculateAttackSpeed();
    public double CritRate => CalculateCritRate();

    // 状态
    public bool IsAlive => CurrentHp > 0;
    public bool InCombat { get; set; } = false;
    public DateTime LastAttackTime { get; set; } = DateTime.MinValue;

    // 装备
    public Items.Equipment Equipment { get; set; } = new();

    // 背包
    public Items.Inventory Inventory { get; set; } = new(40);

    // 技能
    public List<Skills.Skill> Skills { get; set; } = new();

    /// <summary>
    /// 构造函数
    /// </summary>
    public Character(CharacterClass @class)
    {
        Class = @class;
        InitializeStats();
        InitializeSkills();
        CurrentHp = MaxHp;
        CurrentMp = MaxMp;
    }

    /// <summary>
    /// 初始化基础属性
    /// </summary>
    private void InitializeStats()
    {
        switch (Class)
        {
            case CharacterClass.Warrior:
                MaxHp = 150 + Level * 15;
                MaxMp = 50 + Level * 5;
                Strength = 15;
                Intelligence = 8;
                Agility = 10;
                Luck = 5;
                break;

            case CharacterClass.Wizard:
                MaxHp = 80 + Level * 8;
                MaxMp = 150 + Level * 15;
                Strength = 8;
                Intelligence = 16;
                Agility = 10;
                Luck = 5;
                break;

            case CharacterClass.Taoist:
                MaxHp = 100 + Level * 10;
                MaxMp = 100 + Level * 10;
                Strength = 10;
                Intelligence = 12;
                Agility = 12;
                Luck = 7;
                break;
        }
    }

    /// <summary>
    /// 初始化技能
    /// </summary>
    private void InitializeSkills()
    {
        Skills = Class switch
        {
            CharacterClass.Warrior => TextLegend.Core.Skills.WarriorSkills.GetAll(),
            CharacterClass.Wizard => TextLegend.Core.Skills.WizardSkills.GetAll(),
            CharacterClass.Taoist => TextLegend.Core.Skills.TaoistSkills.GetAll(),
            _ => new List<TextLegend.Core.Skills.Skill>()
        };
    }

    /// <summary>
    /// 计算最小攻击力
    /// </summary>
    private int CalculateMinAttack()
    {
        int baseAttack = Class switch
        {
            CharacterClass.Warrior => 5 + Level * 2,
            CharacterClass.Wizard => 2 + Level,
            CharacterClass.Taoist => 3 + Level,
            _ => 1
        };

        int weaponBonus = Equipment.Weapon?.MinAttack ?? 0;
        int strBonus = Strength / 5;
        int intBonus = Class == CharacterClass.Wizard ? Intelligence / 5 : 0;

        return baseAttack + weaponBonus + strBonus + intBonus;
    }

    /// <summary>
    /// 计算最大攻击力
    /// </summary>
    private int CalculateMaxAttack()
    {
        int baseAttack = Class switch
        {
            CharacterClass.Warrior => 8 + Level * 3,
            CharacterClass.Wizard => 4 + Level * 2,
            CharacterClass.Taoist => 5 + Level * 2,
            _ => 2
        };

        int weaponBonus = Equipment.Weapon?.MaxAttack ?? 0;
        int strBonus = Strength / 4;
        int intBonus = Class == CharacterClass.Wizard ? Intelligence / 4 : 0;

        return baseAttack + weaponBonus + strBonus + intBonus;
    }

    /// <summary>
    /// 计算最小防御力
    /// </summary>
    private int CalculateMinDefense()
    {
        int baseDefense = 2 + Level / 2;
        int armourBonus = Equipment.Armour?.MinDefense ?? 0;
        int helmetBonus = Equipment.Helmet?.MinDefense ?? 0;
        int agiBonus = Agility / 10;

        return baseDefense + armourBonus + helmetBonus + agiBonus;
    }

    /// <summary>
    /// 计算最大防御力
    /// </summary>
    private int CalculateMaxDefense()
    {
        int baseDefense = 4 + Level;
        int armourBonus = Equipment.Armour?.MaxDefense ?? 0;
        int helmetBonus = Equipment.Helmet?.MaxDefense ?? 0;
        int agiBonus = Agility / 8;

        return baseDefense + armourBonus + helmetBonus + agiBonus;
    }

    /// <summary>
    /// 计算攻击速度（毫秒）
    /// </summary>
    private int CalculateAttackSpeed()
    {
        int baseSpeed = 2000;
        int agiBonus = Agility * 20;

        return Math.Max(500, baseSpeed - agiBonus);
    }

    /// <summary>
    /// 计算暴击率
    /// </summary>
    private double CalculateCritRate()
    {
        return 0.01 + Luck * 0.01; // 基础1% + 幸运值%
    }

    /// <summary>
    /// 获取等级所需经验
    /// </summary>
    public static int GetExpForLevel(int level)
    {
        if (level <= 1) return 0;
        return (int)(100 * Math.Pow(1.15, level - 1));
    }

    /// <summary>
    /// 增加经验值
    /// </summary>
    public bool GainExperience(long amount)
    {
        Experience += amount;

        while (Experience >= MaxExperience && Level < 100)
        {
            Experience -= MaxExperience;
            LevelUp();
        }

        return true;
    }

    /// <summary>
    /// 升级
    /// </summary>
    private void LevelUp()
    {
        Level++;

        int oldMaxHp = MaxHp;
        int oldMaxMp = MaxMp;

        InitializeStats();

        int hpGain = MaxHp - oldMaxHp;
        int mpGain = MaxMp - oldMaxMp;

        CurrentHp += hpGain;
        CurrentMp += mpGain;

        Console.WriteLine($"\n========== 升级！ ==========");
        Console.WriteLine($"恭喜 {Name} 升到了 {Level} 级！");
        Console.WriteLine($"HP +{hpGain}  MP +{mpGain}");
        Console.WriteLine($"当前 HP: {CurrentHp}/{MaxHp}  MP: {CurrentMp}/{MaxMp}");
        Console.WriteLine("===========================\n");
    }

    /// <summary>
    /// 受到伤害
    /// </summary>
    public void TakeDamage(int damage)
    {
        int actualDamage = Math.Max(1, damage - MaxDefense / 2);
        CurrentHp = Math.Max(0, CurrentHp - actualDamage);

        if (CurrentHp == 0)
        {
            Die();
        }
    }

    /// <summary>
    /// 死亡
    /// </summary>
    public void Die()
    {
        Console.WriteLine($"\n{Name} 倒下了...");
        InCombat = false;
        // TODO: 死亡复活逻辑
    }

    /// <summary>
    /// 回复生命值
    /// </summary>
    public void Heal(int amount)
    {
        CurrentHp = Math.Min(MaxHp, CurrentHp + amount);
    }

    /// <summary>
    /// 回复魔法值
    /// </summary>
    public void RestoreMp(int amount)
    {
        CurrentMp = Math.Min(MaxMp, CurrentMp + amount);
    }

    /// <summary>
    /// 自动回复（每秒）
    /// </summary>
    public void Regenerate()
    {
        if (!InCombat)
        {
            int hpRegen = MaxHp / 100 + 1;
            int mpRegen = MaxMp / 50 + 2;

            Heal(hpRegen);
            RestoreMp(mpRegen);
        }
        else
        {
            RestoreMp(MaxMp / 100 + 1);
        }
    }

    /// <summary>
    /// 获取状态描述
    /// </summary>
    public string GetStatusText()
    {
        return $"""
            ====== 角色信息 ======
            姓名: {Name}
            职业: {Class.GetName()}
            等级: {Level} ({Experience}/{MaxExperience})

            === 属性 ===
            HP: {CurrentHp}/{MaxHp}
            MP: {CurrentMp}/{MaxMp}
            力量: {Strength}  智力: {Intelligence}
            敏捷: {Agility}  幸运: {Luck}

            === 战斗属性 ===
            攻击: {MinAttack}-{MaxAttack}
            防御: {MinDefense}-{MaxDefense}
            攻速: {AttackSpeed}ms
            暴击: {CritRate:P1}
            =====================
            """;
    }
}
