public class Armor : Item
{
    public override void NewItem(
        string[] text = null
    )
    {
        base.NewItem(text);
        
        if(text != null && text.Length >= 3)
        {    
            Protection = Input.Int(0, int.MaxValue, text[2]);
        }
        else
        {
            text =  [
                "What Is Your Protaction?\nInput A Number!"
            ];
            Protection = Input.Int(0, int.MaxValue, text[0]);
        }
    }

    float _protection;
    public float Protection
    {
        set => _protection = value == 0 ? Input.Int(1, int.MaxValue, "What Is Your Minimal Damage?\nInput A Number!") : value; 
        get => _protection;
    }

    public override string ToString()
    {
        string text = base.ToString();
        text += $"Protection: {Protection}\n";

        return text;
    }
}