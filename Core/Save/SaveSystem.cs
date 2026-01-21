using System.Text.Json;

namespace TextLegend.Core.Save;

/// <summary>
/// 存档系统
/// </summary>
public class SaveSystem
{
    private static readonly string SaveDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Saves");
    private static readonly string SaveFile = Path.Combine(SaveDir, "character.json");

    /// <summary>
    /// 保存角色
    /// </summary>
    public static void SaveCharacter(Character character)
    {
        try
        {
            // 确保存档目录存在
            if (!Directory.Exists(SaveDir))
            {
                Directory.CreateDirectory(SaveDir);
            }

            // 创建存档数据
            var saveData = new CharacterSaveData
            {
                Name = character.Name,
                Class = character.Class,
                Level = character.Level,
                Experience = character.Experience,
                CurrentHp = character.CurrentHp,
                CurrentMp = character.CurrentMp,
                Strength = character.Strength,
                Intelligence = character.Intelligence,
                Agility = character.Agility,
                Luck = character.Luck,
                X = character.X,
                Y = character.Y,
                MapName = character.MapName,
                SaveTime = DateTime.Now
            };

            // 保存装备
            if (character.Equipment.Weapon != null)
                saveData.Weapon = SerializeItem(character.Equipment.Weapon);
            if (character.Equipment.Armour != null)
                saveData.Armour = SerializeItem(character.Equipment.Armour);
            if (character.Equipment.Helmet != null)
                saveData.Helmet = SerializeItem(character.Equipment.Helmet);

            // 保存背包
            saveData.InventoryItems = new List<string?>();
            for (int i = 0; i < character.Inventory.Capacity; i++)
            {
                var item = character.Inventory.GetItem(i);
                if (item != null)
                {
                    saveData.InventoryItems.Add(SerializeItem(item));
                }
                else
                {
                    saveData.InventoryItems.Add(null);
                }
            }

            // 序列化为JSON
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };

            string json = JsonSerializer.Serialize(saveData, options);
            File.WriteAllText(SaveFile, json);

            Console.WriteLine($">>> 游戏已保存 ({DateTime.Now:yyyy-MM-dd HH:mm:ss})");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"保存失败: {ex.Message}");
        }
    }

    /// <summary>
    /// 加载角色
    /// </summary>
    public static Character? LoadCharacter()
    {
        try
        {
            if (!File.Exists(SaveFile))
            {
                Console.WriteLine("没有找到存档文件");
                return null;
            }

            string json = File.ReadAllText(SaveFile);
            var options = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };

            var saveData = JsonSerializer.Deserialize<CharacterSaveData>(json, options);
            if (saveData == null)
            {
                Console.WriteLine("存档文件损坏");
                return null;
            }

            // 创建角色
            var character = new Character(saveData.Class)
            {
                Name = saveData.Name,
                Level = saveData.Level,
                Experience = saveData.Experience,
                CurrentHp = saveData.CurrentHp,
                CurrentMp = saveData.CurrentMp,
                Strength = saveData.Strength,
                Intelligence = saveData.Intelligence,
                Agility = saveData.Agility,
                Luck = saveData.Luck,
                X = saveData.X,
                Y = saveData.Y,
                MapName = saveData.MapName
            };

            // 加载装备
            if (!string.IsNullOrEmpty(saveData.Weapon))
                character.Equipment.Weapon = DeserializeItem(saveData.Weapon);
            if (!string.IsNullOrEmpty(saveData.Armour))
                character.Equipment.Armour = DeserializeItem(saveData.Armour);
            if (!string.IsNullOrEmpty(saveData.Helmet))
                character.Equipment.Helmet = DeserializeItem(saveData.Helmet);

            // 加载背包
            if (saveData.InventoryItems != null)
            {
                for (int i = 0; i < saveData.InventoryItems.Count; i++)
                {
                    var itemJson = saveData.InventoryItems[i];
                    if (!string.IsNullOrEmpty(itemJson))
                    {
                        var item = DeserializeItem(itemJson);
                        if (item != null)
                        {
                            character.Inventory.AddItem(item);
                        }
                    }
                }
            }

            Console.WriteLine($">>> 存档已加载 (保存时间: {saveData.SaveTime:yyyy-MM-dd HH:mm:ss})");
            return character;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"加载失败: {ex.Message}");
            return null;
        }
    }

    /// <summary>
    /// 序列化物品
    /// </summary>
    private static string SerializeItem(Items.Item item)
    {
        return JsonSerializer.Serialize(item);
    }

    /// <summary>
    /// 反序列化物品
    /// </summary>
    private static Items.Item? DeserializeItem(string json)
    {
        try
        {
            return JsonSerializer.Deserialize<Items.Item>(json);
        }
        catch
        {
            return null;
        }
    }

    /// <summary>
    /// 删除存档
    /// </summary>
    public static void DeleteSave()
    {
        if (File.Exists(SaveFile))
        {
            File.Delete(SaveFile);
            Console.WriteLine("存档已删除");
        }
    }

    /// <summary>
    /// 检查存档是否存在
    /// </summary>
    public static bool SaveExists()
    {
        return File.Exists(SaveFile);
    }
}

/// <summary>
/// 角色存档数据
/// </summary>
public class CharacterSaveData
{
    public string Name { get; set; } = "";
    public CharacterClass Class { get; set; }
    public int Level { get; set; }
    public long Experience { get; set; }
    public int CurrentHp { get; set; }
    public int CurrentMp { get; set; }
    public int Strength { get; set; }
    public int Intelligence { get; set; }
    public int Agility { get; set; }
    public int Luck { get; set; }
    public int X { get; set; }
    public int Y { get; set; }
    public string MapName { get; set; } = "";
    public DateTime SaveTime { get; set; }

    public string? Weapon { get; set; }
    public string? Armour { get; set; }
    public string? Helmet { get; set; }
    public List<string?>? InventoryItems { get; set; }
}
