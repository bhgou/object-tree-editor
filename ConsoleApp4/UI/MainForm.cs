using ConsoleApp4.Models;
using ConsoleApp4.Services;
namespace ConsoleApp4.UI;

public sealed class MainForm : Form
{
    private readonly TreeModelService model = new();
    private readonly TreeView tree = new() { Dock = DockStyle.Fill, HideSelection = false, BorderStyle = BorderStyle.None, ItemHeight = 30 };
    private readonly ListBox characteristics = new() { Dock = DockStyle.Fill, BorderStyle = BorderStyle.None, IntegralHeight = false };
    private readonly Label title = new() { Dock = DockStyle.Top, Height = 60, Padding = new Padding(15), Text = "Выберите объект", Font = new Font("Segoe UI", 15, FontStyle.Bold) };
    private readonly Label status = new() { Dock = DockStyle.Bottom, Height = 34, Padding = new Padding(12, 7, 0, 0) };
    private readonly GraphView graph = new() { Dock = DockStyle.Fill };
    private readonly Button addObject;
    private readonly Button removeObject;
    private readonly Button addCharacteristic;
    private readonly Button removeCharacteristic;
    private TreeObject? Selected
    {
        get
        {
            if (tree.SelectedNode == null)
            {
                return null;
            }

            TreeObject selectedObject = (TreeObject)tree.SelectedNode.Tag;
            return selectedObject;
        }
    }

    public MainForm()
    {
        Text = "";
        Font = new Font("Segoe UI", 10);
        BackColor = Color.FromArgb(245, 247, 251);
        ClientSize = new Size(1120, 740);
        MinimumSize = new Size(900, 600);
        StartPosition = FormStartPosition.CenterScreen;
        var toolbar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 64, Padding = new Padding(10), BackColor = Color.White };
        Button newModel = MakeButton("Новая модель");
        newModel.Click += CreateModel_Click;
        toolbar.Controls.Add(newModel);

        addObject = MakeButton("+ Объект");
        addObject.Click += AddObject_Click;

        removeObject = MakeButton("Удалить объект");
        removeObject.Click += RemoveObject_Click;
        toolbar.Controls.Add(addObject);
        toolbar.Controls.Add(removeObject);
        Button expandAll = MakeButton("Развернуть всё");
        expandAll.Click += ExpandAll_Click;
        toolbar.Controls.Add(expandAll);
        var split = new SplitContainer { Dock = DockStyle.Fill, SplitterDistance = 330, FixedPanel = FixedPanel.Panel1 };
        split.Panel1.Controls.Add(tree);
        split.Panel1.Controls.Add(new Label { Text = "СТРУКТУРА ОБЪЕКТА", Dock = DockStyle.Top, Height = 40, Padding = new Padding(12), BackColor = Color.White });
        var tabs = new TabControl { Dock = DockStyle.Fill };
        var propertiesTab = new TabPage("Характеристики") { Padding = new Padding(12), BackColor = Color.White };
        var propertyButtons = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 52 };
        addCharacteristic = MakeButton("+ Характеристика");
        addCharacteristic.Click += AddCharacteristic_Click;

        removeCharacteristic = MakeButton("Удалить характеристику");
        removeCharacteristic.Click += RemoveCharacteristic_Click;
        propertyButtons.Controls.Add(addCharacteristic);
        propertyButtons.Controls.Add(removeCharacteristic);
        propertiesTab.Controls.Add(characteristics);
        propertiesTab.Controls.Add(title);
        propertiesTab.Controls.Add(propertyButtons);
        var graphTab = new TabPage("Графическая схема");
        graphTab.Controls.Add(graph);
        tabs.TabPages.Add(propertiesTab);
        tabs.TabPages.Add(graphTab);
        split.Panel2.Controls.Add(tabs);
        Controls.Add(split);
        Controls.Add(toolbar);
        Controls.Add(status);
        tree.AfterSelect += Tree_AfterSelect;
        characteristics.SelectedIndexChanged += Characteristics_SelectedIndexChanged;
        RefreshTree();
    }

    private static Button MakeButton(string text)
    {
        var button = new Button { Text = text, AutoSize = true, Height = 34, Padding = new Padding(7, 2, 7, 2), FlatStyle = FlatStyle.Flat, BackColor = Color.White, Margin = new Padding(3, 3, 8, 3) };
        button.FlatAppearance.BorderColor = Color.FromArgb(200, 211, 225);
        return button;
    }

    private void CreateModel_Click(object? sender, EventArgs e)
    {
        CreateModel();
    }

    private void AddObject_Click(object? sender, EventArgs e)
    {
        AddObject();
    }

    private void RemoveObject_Click(object? sender, EventArgs e)
    {
        RemoveObject();
    }

    private void AddCharacteristic_Click(object? sender, EventArgs e)
    {
        AddCharacteristic();
    }

    private void RemoveCharacteristic_Click(object? sender, EventArgs e)
    {
        RemoveCharacteristic();
    }

    private void ExpandAll_Click(object? sender, EventArgs e)
    {
        tree.ExpandAll();
    }

    private void Tree_AfterSelect(object? sender, TreeViewEventArgs e)
    {
        RefreshDetails();
    }

    private void Characteristics_SelectedIndexChanged(object? sender, EventArgs e)
    {
        removeCharacteristic.Enabled = characteristics.SelectedIndex >= 0;
    }

    private void CreateModel()
    {
        if (model.Root != null && MessageBox.Show(this, "Заменить текущую модель? Несохранённые данные будут потеряны.", "Новая модель", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        var root = ModelWizard.Create(this);
        if (root == null) return;
        model.SetRoot(root);
        RefreshTree(root);
    }

    private void AddObject()
    {
        TreeObject? parent = Selected;
        if (parent == null)
        {
            return;
        }
        var name = InputDialog.Ask(this, "Добавление объекта", $"Новый объект в составе «{parent.Name}»:");
        if (name != null) RefreshTree(model.AddObject(parent, name));
    }

    private void RemoveObject()
    {
        TreeObject? obj = Selected;
        if (obj == null)
        {
            return;
        }
        if (MessageBox.Show(this, $"Удалить «{obj.Name}» и все вложенные объекты?", "Удаление объекта", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
        TreeObject? parent = null;
        if (tree.SelectedNode != null)
        {
            if (tree.SelectedNode.Parent != null)
            {
                parent = (TreeObject)tree.SelectedNode.Parent.Tag;
            }
        }
        model.RemoveObject(obj);
        RefreshTree(parent);
    }

    private void AddCharacteristic()
    {
        TreeObject? obj = Selected;
        if (obj == null)
        {
            return;
        }
        var value = InputDialog.Ask(this, "Добавление характеристики", $"Характеристика объекта «{obj.Name}»:");
        if (value == null) return;
        model.AddCharacteristic(obj, value);
        RefreshDetails();
        graph.SetModel(model.Root);
    }

    private void RemoveCharacteristic()
    {
        TreeObject? obj = Selected;
        if (obj == null)
        {
            return;
        }

        if (characteristics.SelectedItem == null)
        {
            return;
        }
        string value = (string)characteristics.SelectedItem;
        model.RemoveCharacteristic(obj, value);
        RefreshDetails();
        graph.SetModel(model.Root);
    }

    private void RefreshTree(TreeObject? selected = null)
    {
        tree.BeginUpdate();
        tree.Nodes.Clear();
        if (model.Root != null)
        {
            tree.Nodes.Add(BuildNode(model.Root));
            tree.ExpandAll();
            tree.SelectedNode = FindNode(tree.Nodes[0], selected ?? model.Root);
        }
        tree.EndUpdate();
        graph.SetModel(model.Root);
        RefreshDetails();
    }

    private static TreeNode BuildNode(TreeObject obj)
    {
        var node = new TreeNode(obj.Name) { Tag = obj };
        foreach (var child in obj.Children) node.Nodes.Add(BuildNode(child));
        return node;
    }

    private static TreeNode? FindNode(TreeNode node, TreeObject target)
    {
        if (ReferenceEquals(node.Tag, target)) return node;
        foreach (TreeNode child in node.Nodes)
        {
            TreeNode? found = FindNode(child, target);
            if (found != null)
            {
                return found;
            }
        }
        return null;
    }

    private void RefreshDetails()
    {
        characteristics.Items.Clear();
        var obj = Selected;
        title.Text = obj?.Name ?? "Создайте модель, чтобы начать";
        if (obj != null)
            foreach (var value in obj.Characteristics) characteristics.Items.Add(value);
        addObject.Enabled = removeObject.Enabled = addCharacteristic.Enabled = obj != null;
        removeCharacteristic.Enabled = characteristics.SelectedIndex >= 0;
        status.Text = obj == null ? "" : $"Вложенных объектов: {obj.Children.Count}       Характеристик: {obj.Characteristics.Count}";
    }
}
