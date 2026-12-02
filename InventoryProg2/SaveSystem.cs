using System.Diagnostics;
using System.Runtime.Serialization;
using System.Text.Json;

public class GetJson
{
    public static string Path(string? className, string? extraName = "", bool haveJsonAtEnd = true)
    {
        string path = !string.IsNullOrEmpty(extraName) ? $"{className}-{extraName}" : $"{className}";
        if(haveJsonAtEnd) path += ".json";
        return path;
    }
}

public static class Save
{
    public static List<string> SaveFileInventory = new();
    public static void This<_class>(_class thing, string? extraName = "")
    {
        string dir = GetJson.Path(thing.GetType().ToString(),extraName);
        if(!File.Exists("SaveFileInventory.json")) File.Create($"SaveFileInventory.json");
        if((SaveFileInventory == null || SaveFileInventory.Count == 0) && File.ReadAllBytes("SaveFileInventory.json").Length >0) SaveFileInventory = JsonSerializer.Deserialize<List<string>>(File.ReadAllText($"SaveFileInventory.json"));
        if(SaveFileInventory != null && !SaveFileInventory.Contains(dir)) SaveFileInventory.Add(dir);

        File.WriteAllText($"{dir}", JsonSerializer.Serialize(thing));
        File.WriteAllText($"SaveFileInventory.json", JsonSerializer.Serialize(SaveFileInventory));
    }
}

public static class Load
{
    public static _class This<_class>(string name = "")
    {
        bool haveJsonAtEnd = false;
        string haveExtraName = "";
        Console.WriteLine(GetJson.Path(name, haveExtraName, haveJsonAtEnd));
        return JsonSerializer.Deserialize<_class>(File.ReadAllText($"{GetJson.Path(name, haveExtraName, haveJsonAtEnd)}"));    
    
    }

    public static Inventory LoadInventory()
    {
        Inventory inv = new();
        Save.SaveFileInventory = JsonSerializer.Deserialize<List<string>>(File.ReadAllText($"SaveFileInventory.json"));
        for (int i = 0; i < Save.SaveFileInventory.Count; i++)
        {
            if(Save.SaveFileInventory[i].Contains("Character")) continue;

            if(Save.SaveFileInventory[i].Contains("Item")) continue;
                inv.Items.Add(AddItem<Item>(i));
            
        }

        Item AddItem<ItemType>(int index) where ItemType : Item
        {
            if(Save.SaveFileInventory[index].Contains($"{typeof(ItemType)}"))
            {
                var item = Load.This<ItemType>(Save.SaveFileInventory[index]);
                if (item is Item)
                {
                    return item;  
                }
            }
            return null;
        }

        return inv;
    }
}

public static class Remove
{
    public static void Evrything()
    {
        Save.SaveFileInventory = JsonSerializer.Deserialize<List<string>>(File.ReadAllText($"SaveFileInventory.json"));
        
        foreach (string file in Save.SaveFileInventory)
        {
            File.Delete(file);
        }

        File.Delete("SaveFileInventory.json");
    }
}