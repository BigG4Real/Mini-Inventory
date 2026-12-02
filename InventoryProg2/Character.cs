public class Character
{
    private int _maxHp;
    private int _hp;
    private string? _name;

    public int MaxHp
    {
        set => _maxHp = value == 0 ? Input.Int(1, int.MaxValue, "What Is Your Max HP?\nInput A Number!") : _maxHp; 
        get => _maxHp;
    }
    public int Hp
    {
        set => _hp = Math.Clamp(value, 0, _maxHp);
        get => _hp;
    }
    public string Name
    {
        set => _name = string.IsNullOrEmpty(value) ? Input.Text("What Is Your Name?!\nType A Text!") : _name;
        get => _name;
    }

    public void NewCharacter()
    {
        //Set hp and max health
        Name = "";
        MaxHp = 0;
        Hp = MaxHp;
    }

    Inventory Backpack = new Inventory();
    
    public void SetInventory(Inventory inventory)
    => Backpack = inventory;
     

    public void AddItem(Item itemToAdd)
    {
        Backpack.Items.Add(itemToAdd);
    }
    public string DisplayInventory() => Backpack.Display();
    
}