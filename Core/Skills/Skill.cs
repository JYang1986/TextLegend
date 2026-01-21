namespace TextLegend.Core.Skills;

/// <summary>
/// 技能类
/// </summary>
public class Skill
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public CharacterClass CharacterClass { get; set; }
    public SkillType Type { get; set; }
    public int Level { get; set; } = 1;
    public int MaxLevel { get; set; } = 3;
    public int RequiredLevel { get; set; } = 1;

    // 技能属性
    public int DamagePercent { get; set; } = 100;  // 伤害百分比
    public int MpCost { get; set; } = 10;          // MP消耗
    public int Cooldown { get; set; } = 0;         // 冷却时间（秒）
    public int Range { get; set; } = 1;            // 攻击范围

    private DateTime _lastUseTime = DateTime.MinValue;

    /// <summary>
    /// 是否可以使用
    /// </summary>
    public bool CanUse(int currentMp, int playerLevel = 1)
    {
        // 检查等级要求
        if (playerLevel < RequiredLevel)
        {
            Console.WriteLine($"{Name}: 需要 {RequiredLevel} 级才能使用！(当前: {playerLevel} 级)");
            return false;
        }

        if (currentMp < MpCost)
        {
            Console.WriteLine($"{Name}: MP不足！需要 {MpCost} MP");
            return false;
        }

        if (Cooldown > 0)
        {
            var elapsed = (DateTime.Now - _lastUseTime).TotalSeconds;
            if (elapsed < Cooldown)
            {
                Console.WriteLine($"{Name}: 冷却中 ({Cooldown - elapsed:F1}秒)");
                return false;
            }
        }

        return true;
    }

    /// <summary>
    /// 使用技能
    /// </summary>
    public int Use(Character character, Combat.Monster target)
    {
        _lastUseTime = DateTime.Now;

        int baseDamage = character.MaxAttack;
        int damage = (int)(baseDamage * DamagePercent / 100.0);

        // 技能等级加成
        damage = (int)(damage * (1 + Level * 0.3));

        // 暴击判定
        if (DateTime.Now.Ticks % 100 < character.CritRate * 100)
        {
            damage = (int)(damage * 1.5);
            Console.WriteLine($"[暴击!] {Name} 造成 {damage} 点伤害！");
        }
        else
        {
            Console.WriteLine($"{Name} 造成 {damage} 点伤害");
        }

        character.CurrentMp -= MpCost;
        return damage;
    }

    /// <summary>
    /// 获取技能描述
    /// </summary>
    public string GetDescription()
    {
        string typeStr = Type switch
        {
            SkillType.Active => "主动",
            SkillType.Passive => "被动",
            SkillType.Ultimate => "终极",
            _ => ""
        };

        var sb = new System.Text.StringBuilder();
        sb.AppendLine($"========== {Name} ==========");
        sb.AppendLine($"类型: {typeStr}  等级: {Level}/{MaxLevel}");
        sb.AppendLine($"伤害: {DamagePercent}%  MP消耗: {MpCost}");
        if (Cooldown > 0)
            sb.AppendLine($"冷却: {Cooldown}秒");
        if (Range > 1)
            sb.AppendLine($"范围: {Range}格");
        sb.AppendLine("==============================");
        return sb.ToString();
    }
}

/// <summary>
/// 技能类型枚举
/// </summary>
public enum SkillType
{
    Active,    // 主动技能
    Passive,  // 被动技能
    Ultimate  // 终极技能
}

/// <summary>
/// 战士技能数据
/// </summary>
public static class WarriorSkills
{
    public static List<Skill> GetAll()
    {
        return new List<Skill>
        {
            new Skill { Id = 1, Name = "基础剑术", CharacterClass = CharacterClass.Warrior, Type = SkillType.Active, DamagePercent = 120, MpCost = 5, Cooldown = 2 },
            new Skill { Id = 2, Name = "烈火剑法", CharacterClass = CharacterClass.Warrior, Type = SkillType.Active, DamagePercent = 200, MpCost = 20, Cooldown = 10, RequiredLevel = 20 },
            new Skill { Id = 3, Name = "半月弯刀", CharacterClass = CharacterClass.Warrior, Type = SkillType.Active, DamagePercent = 150, MpCost = 15, Range = 2, Cooldown = 5, RequiredLevel = 10 },
        };
    }
}

/// <summary>
/// 法师技能数据
/// </summary>
public static class WizardSkills
{
    public static List<Skill> GetAll()
    {
        return new List<Skill>
        {
            new Skill { Id = 11, Name = "火球术", CharacterClass = CharacterClass.Wizard, Type = SkillType.Active, DamagePercent = 150, MpCost = 8, Range = 3, Cooldown = 2 },
            new Skill { Id = 12, Name = "抗拒火环", CharacterClass = CharacterClass.Wizard, Type = SkillType.Active, DamagePercent = 100, MpCost = 15, Range = 2, Cooldown = 5, RequiredLevel = 10 },
            new Skill { Id = 13, Name = "冰咆哮", CharacterClass = CharacterClass.Wizard, Type = SkillType.Active, DamagePercent = 250, MpCost = 40, Range = 3, Cooldown = 15, RequiredLevel = 20 },
        };
    }
}

/// <summary>
/// 道士技能数据
/// </summary>
public static class TaoistSkills
{
    public static List<Skill> GetAll()
    {
        return new List<Skill>
        {
            new Skill { Id = 21, Name = "治愈术", CharacterClass = CharacterClass.Taoist, Type = SkillType.Active, DamagePercent = 0, MpCost = 10, Cooldown = 3 },
            new Skill { Id = 22, Name = "灵魂火符", CharacterClass = CharacterClass.Taoist, Type = SkillType.Active, DamagePercent = 130, MpCost = 8, Cooldown = 2, RequiredLevel = 10 },
            new Skill { Id = 23, Name = "召唤骷髅", CharacterClass = CharacterClass.Taoist, Type = SkillType.Active, DamagePercent = 0, MpCost = 30, Cooldown = 60, RequiredLevel = 15 },
        };
    }
}
