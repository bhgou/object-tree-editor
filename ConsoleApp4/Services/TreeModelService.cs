using ConsoleApp4.Models;
namespace ConsoleApp4.Services;

public class TreeModelService
{
    public TreeObject? Root { get; private set; }

    public void SetRoot(TreeObject root)
    {
        Root = root;
    }
    public TreeObject AddObject(TreeObject parent, string name)
    {
        var child = new TreeObject(Validate(name));
        parent.Children.Add(child);
        return child;
    }

    public void AddCharacteristic(TreeObject obj, string value)
    {
        obj.Characteristics.Add(Validate(value));
    }

    public bool RemoveCharacteristic(TreeObject obj, string value)
    {
       return obj.Characteristics.Remove(Validate(value));
    }
    public void RemoveObject(TreeObject target)
    {
        if (ReferenceEquals(Root, target))
            Root = null;
        else if
            (Root != null) RemoveFrom(Root, target);
    }
    private static bool RemoveFrom(TreeObject parent, TreeObject target)
    {
        if (parent.Children.Remove(target))
            return true;
        foreach (var child in parent.Children)
            if (RemoveFrom(child, target))
                return true;
        return false;
    }
    private static string Validate(string value) => string.IsNullOrWhiteSpace(value)
        ? throw new ArgumentException("Значение не должно быть пустым.") : value.Trim();
}
