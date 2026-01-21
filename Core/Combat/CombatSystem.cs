namespace TextLegend.Core.Combat;

/// <summary>
/// 战斗系统
/// </summary>
public class CombatSystem
{
    private Character? _player;
    private Monster? _currentMonster;
    private DateTime _lastPlayerAttack = DateTime.MinValue;
    private DateTime _lastMonsterAttack = DateTime.MinValue;

    /// <summary>
    /// 设置玩家
    /// </summary>
    public void SetPlayer(Character player)
    {
        _player = player;
    }

    /// <summary>
    /// 生成怪物
    /// </summary>
    public void SpawnMonster()
    {
        if (_player == null) return;

        _currentMonster = MonsterSpawner.Spawn(_player.Level);
        _currentMonster.X = _player.X + Random.Shared.Next(-3, 4);
        _currentMonster.Y = _player.Y + Random.Shared.Next(-3, 4);

        Console.WriteLine($"\n>>> {_currentMonster.Name} 出现了！");
        Console.WriteLine(_currentMonster.GetDescription());
    }

    /// <summary>
    /// 战斗更新（每帧调用）
    /// </summary>
    public void Update()
    {
        if (_player == null || !_player.IsAlive) return;

        // 如果没有怪物，生成新怪物
        if (_currentMonster == null || !_currentMonster.IsAlive)
        {
            if (_currentMonster != null && !_currentMonster.IsAlive)
            {
                HandleMonsterDeath();
            }
            SpawnMonster();
            return;
        }

        _player.InCombat = true;

        // 玩家攻击
        if (CanPlayerAttack())
        {
            PlayerAttack();
        }

        // 怪物攻击
        if (_currentMonster.IsAlive && CanMonsterAttack())
        {
            MonsterAttack();
        }

        // 检查战斗结束
        if (!_player.IsAlive || !_currentMonster.IsAlive)
        {
            _player.InCombat = false;
        }
    }

    /// <summary>
    /// 玩家是否可以攻击
    /// </summary>
    private bool CanPlayerAttack()
    {
        if (_player == null) return false;
        var elapsed = DateTime.Now - _lastPlayerAttack;
        return elapsed.TotalMilliseconds >= _player.AttackSpeed;
    }

    /// <summary>
    /// 玩家攻击
    /// </summary>
    private void PlayerAttack()
    {
        if (_player == null || _currentMonster == null) return;

        _lastPlayerAttack = DateTime.Now;

        // 计算伤害
        int damage = Random.Shared.Next(_player.MinAttack, _player.MaxAttack + 1);

        // 暴击判定
        bool isCrit = Random.Shared.NextDouble() < _player.CritRate;
        if (isCrit)
        {
            damage = (int)(damage * 1.5);
        }

        // 防御减伤
        int actualDamage = Math.Max(1, damage - _currentMonster.MaxDefense / 2);

        _currentMonster.TakeDamage(actualDamage);

        string critStr = isCrit ? "[暴击!] " : "";
        Console.WriteLine($"{critStr}你攻击 {_currentMonster.Name}，造成 {actualDamage} 点伤害！剩余HP: {_currentMonster.CurrentHp}/{_currentMonster.MaxHp}");
    }

    /// <summary>
    /// 怪物是否可以攻击
    /// </summary>
    private bool CanMonsterAttack()
    {
        if (_currentMonster == null) return false;
        var elapsed = DateTime.Now - _lastMonsterAttack;
        return elapsed.TotalMilliseconds >= _currentMonster.AttackSpeed;
    }

    /// <summary>
    /// 怪物攻击
    /// </summary>
    private void MonsterAttack()
    {
        if (_player == null || _currentMonster == null) return;

        _lastMonsterAttack = DateTime.Now;

        int damage = _currentMonster.Attack(_player);

        Console.WriteLine($"{_currentMonster.Name} 攻击你，造成 {damage} 点伤害！剩余HP: {_player.CurrentHp}/{_player.MaxHp}");
    }

    /// <summary>
    /// 处理怪物死亡
    /// </summary>
    private void HandleMonsterDeath()
    {
        if (_currentMonster == null || _player == null) return;

        Console.WriteLine($"\n========== 击败 {_currentMonster.Name} ==========");
        Console.WriteLine($"获得经验: {_currentMonster.ExpReward}");
        Console.WriteLine($"获得金币: {_currentMonster.GoldReward}");

        _player.GainExperience(_currentMonster.ExpReward);

        // 掉落物品
        if (_currentMonster.DropItems != null && _currentMonster.DropItems.Count > 0)
        {
            Console.WriteLine("\n获得物品:");
            foreach (var item in _currentMonster.DropItems)
            {
                var (name, color) = item.GetNameWithColor();
                Console.ForegroundColor = color;
                Console.WriteLine($"  - {name}");
                Console.ResetColor();
                _player.Inventory.AddItem(item);
            }
        }

        Console.WriteLine("==========================================\n");
    }

    /// <summary>
    /// 使用技能
    /// </summary>
    public void UseSkill(int skillIndex)
    {
        if (_player == null || _currentMonster == null) return;

        if (skillIndex < 0 || skillIndex >= _player.Skills.Count)
        {
            Console.WriteLine("技能索引无效");
            return;
        }

        var skill = _player.Skills[skillIndex];

        if (!skill.CanUse(_player.CurrentMp, _player.Level))
        {
            return;
        }

        int damage = skill.Use(_player, _currentMonster);
        _currentMonster.TakeDamage(damage);
    }

    /// <summary>
    /// 获取当前战斗状态
    /// </summary>
    public string GetCombatStatus()
    {
        if (_currentMonster == null)
            return "当前没有怪物";

        return $"""
            ====== 战斗状态 ======
            玩家: {_player?.Name} HP: {_player?.CurrentHp}/{_player?.MaxHp}
            怪物: {_currentMonster.Name} HP: {_currentMonster.CurrentHp}/{_currentMonster.MaxHp}
            =====================
            """;
    }
}
