using System.Runtime.Serialization;
using System.Text.Json;

Character player = new();
if(File.Exists("SaveFileInventory.json")&& File.ReadAllBytes("SaveFileInventory.json").Length >0)
    Save.SaveFileInventory = JsonSerializer.Deserialize<List<string>>(File.ReadAllText($"SaveFileInventory.json"));

if(Save.SaveFileInventory != null && Save.SaveFileInventory.Count != 0)
{
    void NewGameQuestion()
    {
        string question = Input.Text("Do you want to start a new game?\n[Y/N]");
        if(question.ToUpper() == "Y")
        {
            Remove.Evrything();
            Event.NewGame(ref player);
            Save.This<Character>(player);
            Save.SaveFileInventory = null;
            return;
        }
        if(question.ToUpper() == "N")
        {
            player = Load.This<Character>("Character.json");
            player.SetInventory(Load.LoadInventory());
            Event.ViewInventory(ref player);
            return;
        }
        NewGameQuestion();
    }
    NewGameQuestion();
}
else
{
    Event.NewGame(ref player);
}

Console.Clear();

Consumable consumable = Event.Create<Consumable>(["You Found A Consumable What Is It?!\nInput A Text!"]);
player.AddItem(consumable);
Save.This(consumable, $"{consumable.Name}");
Console.Clear();

Weapon weapon = Event.Create<Weapon>(["You Found A Weapon What Is It?!\nInput A Text!"]);
player.AddItem(weapon);
Save.This(weapon, $"{weapon.Name}");
Console.Clear();

Armor armor = Event.Create<Armor>(["You Found A Armor What Is It?!\nInput A Text!"]);
player.AddItem(armor);
Save.This(armor, $"{armor.Name}");
Console.Clear();

Event.ViewInventory(ref player);
