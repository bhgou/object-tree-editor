using ConsoleApp4.Collections;
namespace ConsoleApp4.Models;
public class TreeObject
{
    public string Name { get; set; }

    public MyList<string> Characteristics { get; } = new MyList<string>();

    public MyList<TreeObject> Children { get; } = new MyList<TreeObject>();

    public TreeObject(string name)
    {
        Name = name;
    }
}
