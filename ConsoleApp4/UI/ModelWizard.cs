using ConsoleApp4.Models;
namespace ConsoleApp4.UI;

public static class ModelWizard
{
    public static TreeObject? Create(IWin32Window owner)
    {
        var name = InputDialog.Ask(owner, "Новая модель", "Название корневого объекта:");
        if (name == null)
            return null;
        var root = new TreeObject(name);

        return FillObject(owner, root) == DialogResult.Cancel ? null : root;
    }

    private static DialogResult FillObject(IWin32Window owner, TreeObject obj)
    {
        var characteristics = InputDialog.AskWizardStep(owner, $"Характеристики: {obj.Name}",
            "Перечислите характеристики — каждую с новой строки.\nЕсли характеристик нет, оставьте поле пустым.");

        if (characteristics.Result == DialogResult.Cancel)
            return DialogResult.Cancel;

        foreach (var value in Lines(characteristics.Text))
            obj.Characteristics.Add(value);

        if (characteristics.Result == DialogResult.Retry)
            return DialogResult.Retry;

        var children = InputDialog.AskWizardStep(owner, $"Состав: {obj.Name}",
            "Перечислите вложенные объекты — каждый с новой строки.\nЕсли вложенных объектов нет, оставьте поле пустым.");

        if (children.Result == DialogResult.Cancel)
            return DialogResult.Cancel;

        foreach (var value in Lines(children.Text))
            obj.Children.Add(new TreeObject(value));

        if (children.Result == DialogResult.Retry)
            return DialogResult.Retry;

        foreach (var child in obj.Children)
        {
            var result = FillObject(owner, child);
            if (result != DialogResult.OK)
                return result;
        }
        return DialogResult.OK;
    }
    private static string[] Lines(string text) => text.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
}
