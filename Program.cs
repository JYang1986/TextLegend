using TextLegend.Core;
using TextLegend.Core.Items;
using TextLegend.Core.Combat;
using TextLegend.Core.Save;

namespace TextLegend;

/// <summary>
/// 游戏主程序
/// </summary>
public class Program
{
    private static Character? _player;
    private static CombatSystem _combat = new();
    private static bool _running = true;
    private static DateTime _lastAutoSave = DateTime.MinValue;

    public static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        ShowTitle();

        // 尝试加载存档
        _player = SaveSystem.LoadCharacter();

        if (_player == null)
        {
            // 创建新角色
            _player = CreateNewCharacter();
        }

        _combat.SetPlayer(_player);

        Console.WriteLine("\n按任意键开始游戏...");
        Console.ReadKey(true);
        Console.Clear();

        // 游戏主循环
        GameLoop();
    }

    /// <summary>
    /// 显示标题
    /// </summary>
    private static void ShowTitle()
    {
        Console.WriteLine("""
            ╔══════════════════════════════════════╗
            ║                                      ║
            ║         ███╗   ██╗███████╗          ║
            ║         ████╗  ██║██╔════╝          ║
            ║         ██╔██╗ ██║█████╗            ║
            ║         ██║╚██╗██║██╔══╝            ║
            ║         ██║ ╚████║███████╗          ║
            ║         ╚═╝  ╚═══╝╚══════╝          ║
            ║                                      ║
            ║            文字挂机传奇              ║
            ║         Text Legend v1.0             ║
            ║                                      ║
            ╚══════════════════════════════════════╝
            """);
    }

    /// <summary>
    /// 创建新角色
    /// </summary>
    private static Character CreateNewCharacter()
    {
        Console.WriteLine("\n========== 创建新角色 ==========");

        Console.Write("请输入角色名: ");
        string? name = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(name))
            name = "勇者";

        Console.WriteLine("\n请选择职业:");
        Console.WriteLine("[1] 战士 - 高血高防，近战物理职业");
        Console.WriteLine("[2] 法师 - 高魔攻，远程范围伤害");
        Console.WriteLine("[3] 道士 - 平衡型，可召唤宝宝");

        CharacterClass @class = CharacterClass.Warrior;
        while (true)
        {
            Console.Write("请输入选择 (1-3): ");
            string? input = Console.ReadLine();
            if (input == "1") { @class = CharacterClass.Warrior; break; }
            if (input == "2") { @class = CharacterClass.Wizard; break; }
            if (input == "3") { @class = CharacterClass.Taoist; break; }
            Console.WriteLine("无效选择，请重新输入");
        }

        var character = new Character(@class) { Name = name };
        Console.WriteLine($"\n欢迎, {name}!");
        Console.WriteLine($"职业: {@class.GetName()}");
        Console.WriteLine($"{@class.GetDescription()}");

        // 给予初始装备和物品
        GiveStartingItems(character);

        return character;
    }

    /// <summary>
    /// 给予初始物品
    /// </summary>
    private static void GiveStartingItems(Character character)
    {
        // 初始装备
        var weapon = new Item
        {
            Id = 1,
            Name = "新手木剑",
            Type = ItemType.Weapon,
            Quality = ItemQuality.Common,
            Slot = EquipmentSlot.Weapon,
            MinAttack = 2,
            MaxAttack = 5
        };
        character.Equipment.EquipItem(weapon, character);

        // 初始药水
        for (int i = 0; i < 10; i++)
        {
            character.Inventory.AddItem(new Item
            {
                Id = 100,
                Name = "金创药(小)",
                Type = ItemType.Potion,
                Quality = ItemQuality.Common,
                HealHp = 30,
                StackSize = 50,
                Count = 1,
                Price = 5
            });
        }
    }

    /// <summary>
    /// 游戏主循环
    /// </summary>
    private static void GameLoop()
    {
        var lastUpdate = DateTime.Now;

        while (_running)
        {
            // 游戏逻辑更新
            var now = DateTime.Now;
            var delta = (now - lastUpdate).TotalSeconds;

            if (delta >= 1.0) // 每秒更新一次
            {
                UpdateGame();
                lastUpdate = now;
            }

            // 检查用户输入（非阻塞）
            if (Console.KeyAvailable)
            {
                var key = Console.ReadKey(true);
                HandleInput(key.Key);
            }

            // 自动存档（每5分钟）
            if ((now - _lastAutoSave).TotalMinutes >= 5)
            {
                SaveSystem.SaveCharacter(_player!);
                _lastAutoSave = now;
            }

            Thread.Sleep(100); // 降低CPU使用率
        }

        // 退出前保存
        Console.WriteLine("\n正在保存游戏...");
        SaveSystem.SaveCharacter(_player!);
        Console.WriteLine("游戏已保存，再见！");
    }

    /// <summary>
    /// 更新游戏逻辑
    /// </summary>
    private static void UpdateGame()
    {
        if (_player == null || !_player.IsAlive)
        {
            Console.WriteLine("\n你已死亡！");
            _running = false;
            return;
        }

        // 自动回复
        _player.Regenerate();

        // 战斗更新
        _combat.Update();
    }

    /// <summary>
    /// 处理用户输入
    /// </summary>
    private static void HandleInput(ConsoleKey key)
    {
        switch (key)
        {
            case ConsoleKey.D1: // 查看角色
                ShowCharacterInfo();
                break;

            case ConsoleKey.D2: // 查看背包
                ShowInventory();
                break;

            case ConsoleKey.D3: // 查看装备
                ShowEquipment();
                break;

            case ConsoleKey.D4: // 查看技能
                ShowSkills();
                break;

            case ConsoleKey.D5: // 使用技能
                UseSkill();
                break;

            case ConsoleKey.D6: // 查看战斗状态
                Console.WriteLine(_combat.GetCombatStatus());
                break;

            case ConsoleKey.D9: // 手动存档
                SaveSystem.SaveCharacter(_player!);
                break;

            case ConsoleKey.D0: // 退出
                _running = false;
                break;
        }
    }

    /// <summary>
    /// 显示角色信息
    /// </summary>
    private static void ShowCharacterInfo()
    {
        Console.WriteLine(_player!.GetStatusText());
    }

    /// <summary>
    /// 显示背包
    /// </summary>
    private static void ShowInventory()
    {
        Console.WriteLine(_player!.Inventory.GetDescription());
    }

    /// <summary>
    /// 显示装备
    /// </summary>
    private static void ShowEquipment()
    {
        Console.WriteLine(_player!.Equipment.GetDescription());
    }

    /// <summary>
    /// 显示技能
    /// </summary>
    private static void ShowSkills()
    {
        Console.WriteLine("======= 技能列表 =======");
        for (int i = 0; i < _player!.Skills.Count; i++)
        {
            var skill = _player.Skills[i];
            Console.WriteLine($"[{i + 1}] {skill.Name} (Lv.{skill.Level}/{skill.MaxLevel})");
        }
        Console.WriteLine("========================");
    }

    /// <summary>
    /// 使用技能
    /// </summary>
    private static void UseSkill()
    {
        Console.WriteLine("\n请输入技能编号:");
        ShowSkills();
        Console.Write("选择: ");

        if (int.TryParse(Console.ReadLine(), out int skillNum) && skillNum > 0 && skillNum <= _player!.Skills.Count)
        {
            _combat.UseSkill(skillNum - 1);
        }
        else
        {
            Console.WriteLine("无效的技能编号");
        }
    }
}
