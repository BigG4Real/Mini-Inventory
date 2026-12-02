using System.Text.Json.Serialization;

[JsonDerivedType(typeof(Armor), typeDiscriminator:"armor")]
[JsonDerivedType(typeof(Weapon), typeDiscriminator:"weapon")]
[JsonDerivedType(typeof(Consumable), typeDiscriminator:"consumable")]
public abstract class Item
{
    public virtual void NewItem(
        string[] text = null
    )
    {
        text = text == null ? [
            "You Found A Item What Is It?!\nInput A Text!",
            "How Much Dose It Weight?\nInput A Number!"
        ] : text;
        if(text.Length == 1)
        {
            text = [text[0], "How Much Dose It Weight?\nInput A Number!"];
        }
        Name = Input.Text(text[0]);
        Weight = Input.Int(0, int.MaxValue, text[1]);
        return;
    }

    string _name;
    float _weight;

    public string Name
    {
        get => _name;
        set => _name = string.IsNullOrEmpty(value) ? Input.Text("You Found A Item What Is It?!\nInput A Text!") : value;
    }
    public float Weight
    {
        set => _weight = value == 0 ? Input.Int(0, int.MaxValue, "How Much Dose It Weight?\nInput A Number") : value;
        get => _weight;
    }

    public override string ToString()
    {
        string text = "";
        text += $"Item: {Name}\n";
        text += $"Type: {this.GetType().Name}\n";
        text += $"Weight: {Weight}\n";

        return text;
    }
}