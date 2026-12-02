public class Weapon : Item
{
    public override void NewItem(
        string[] text = null
    )
    {
        base.NewItem(text);
        if(text != null && text.Length >= 4)
        {    
            MinDamage = Input.Int(0, int.MaxValue, text[2]);
            MaxDamage = Input.Int(0, int.MaxValue, text[3]);
        }
        else
        {
            text =  [
                "What Is Your Minimal Damage?\nInput A Number!",
                "What Is Your Maximal Damage?\nInput A Number!"
            ];
            MinDamage = Input.Int(0, int.MaxValue, text[0]);
            MaxDamage = Input.Int(0, int.MaxValue, text[1]);
        }
    }

    int _minDamage; 
    int _maxDamage; 

    public int MinDamage
    {
        set => _minDamage = value == 0 ? Input.Int(1, int.MaxValue, "What Is Your Minimal Damage?\nInput A Number!") : value; 
        get => _minDamage;
    }
    public int MaxDamage
    {
        set => _maxDamage = value == 0 ? Input.Int(1, int.MaxValue, "What Is Your Maximal Damage?\nInput A Number!") : value; 
        get => _maxDamage;
    }
    void SetDamge()
    {
        MinDamage = 0;
        MaxDamage = 0;
        if(MaxDamage <= MinDamage)
        {
            SetDamge();
        }
    }

    public int Attack() => new Random().Next(MinDamage, (MaxDamage + 1));
    
    public override string ToString()
    {
        string text = base.ToString();
        text += $"Least Damge: {MinDamage}\n";
        text += $"Max Damge: {MaxDamage}\n";

        return text;
    }
}