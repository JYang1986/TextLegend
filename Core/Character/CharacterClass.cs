namespace TextLegend.Core;

/// <summary>
/// 职业枚举
/// </summary>
public enum CharacterClass
{
    Warrior,  // 战士
    Wizard,   // 法师
    Taoist    // 道士
}

/// <summary>
/// 职业扩展方法
/// </summary>
public static class CharacterClassExtensions
{
    public static string GetName(this CharacterClass @class)
    {
        return @class switch
        {
            CharacterClass.Warrior => "战士",
            CharacterClass.Wizard => "法师",
            CharacterClass.Taoist => "道士",
            _ => "未知"
        };
    }

    public static string GetDescription(this CharacterClass @class)
    {
        return @class switch
        {
            CharacterClass.Warrior => "近战物理职业，高血高防，生存能力强",
            CharacterClass.Wizard => "远程魔法职业，高魔攻，范围伤害强",
            CharacterClass.Taoist => "平衡型职业，可召唤宝宝辅助战斗",
            _ => "未知职业"
        };
    }
}
