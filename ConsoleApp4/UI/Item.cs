namespace ConsoleApp4.UI;
public class Item
{
    public string Text;
    public Rectangle Bounds;
    public bool Characteristic;

    public Item(string text, Rectangle bounds, bool characteristic)
    {
        Text = text;
        Bounds = bounds;
        Characteristic = characteristic;
    }
}
