public static class Event
{
    public static _iteam Create<_iteam>(string[] questions = null) where _iteam : Item, new()
    {
        _iteam item = new();
        item.NewItem(questions);
        return item;
    }

    public static void ViewInventory(ref Character player)
    {
        Console.Clear();
        Console.WriteLine($"Player Name: {player.Name}");
        Console.WriteLine($"Player Health: {player.Hp}");
        Console.WriteLine($"Player Max Health: {player.MaxHp}\n\n--------------------------\n");
        Console.WriteLine($"Player Inventory:\n\n--------------------------\n");
        Console.WriteLine(player.DisplayInventory());
        Console.WriteLine($"Press Enter To Continue!");
        Console.ReadLine();
    }

    public static void NewGame(ref Character player)
    {
        Console.Clear();
        Save.SaveFileInventory = null;
        player.NewCharacter();   
        Save.This(player);
    } 
}