public class Consumable : Item
{
    public override void NewItem(
        string[] text = null
    )
    {
        base.NewItem(text);
        
        if(text != null && text.Length >= 3)
        {    
            UsesMax = Input.Int(0, int.MaxValue, text[2]);
        }
        else
        {
            text =  [
                "How Many Times Can You Use It?\nInput A Number!"
            ];
            UsesMax = Input.Int(0, int.MaxValue, text[0]);
        }
    }

    int UsesMax;
    int UsesCurrent;
    
    void SetConsumable()
    {
        UsesMax = Input.Int(0, int.MaxValue, "How Many Times Can You Use It?\nInput A Number");
        UsesCurrent = UsesMax;
    }
    public void Use(Character target)
    {
        if(UsesCurrent <= 0)
        {
            Console.WriteLine("No uses left");
            return;
        }
        target.Hp += 10;
        UsesCurrent--;
    }

    public override string ToString()
    {
        string text = base.ToString();
        text += $"Uses Left: {UsesCurrent}\n";

        return text;
    }
}