using ConsoleApp4.Models;
namespace ConsoleApp4.UI;

public class GraphView : Panel
{
    private readonly List<Item> items = new List<Item>();
    private readonly List<Edge> edges = new List<Edge>();
    private const int WidthStep = 210;
    private const int LevelStep = 125;

    public GraphView()
    {
        DoubleBuffered = true;
        AutoScroll = true;
        BackColor = Color.White;
        ResizeRedraw = true;
    }

    public void SetModel(TreeObject? root)
    {
        items.Clear();
        edges.Clear();
        AutoScrollPosition = Point.Empty;

        if (root != null)
        {
            LayoutObject(root, 20, 25);
        }

        UpdateScrollSize();
        Invalidate();
    }

    private void UpdateScrollSize()
    {
        if (items.Count == 0)
        {
            AutoScrollMinSize = Size.Empty;
            return;
        }

        int right = 0;
        int bottom = 0;

        foreach (Item item in items)
        {
            if (item.Bounds.Right > right)
            {
                right = item.Bounds.Right;
            }

            if (item.Bounds.Bottom > bottom)
            {
                bottom = item.Bounds.Bottom;
            }
        }

        AutoScrollMinSize = new Size(right + 30, bottom + 35);
    }

    private static int CountColumns(TreeObject obj)
    {
        int columns = obj.Characteristics.Count;

        foreach (TreeObject child in obj.Children)
        {
            columns += CountColumns(child);
        }

        if (columns == 0)
        {
            columns = 1;
        }

        return columns;
    }

    private Point LayoutObject(TreeObject obj, int left, int top)
    {
        int columns = CountColumns(obj);
        int branchWidth = columns * WidthStep;
        int objectLeft = left + (branchWidth - 180) / 2;

        Rectangle bounds = new Rectangle(objectLeft, top, 180, 54);
        items.Add(new Item(obj.Name, bounds, false));
        Point bottom = new Point(bounds.Left + bounds.Width / 2, bounds.Bottom);
        int x = left;
        int nextLevelTop = top + LevelStep;

        foreach (string value in obj.Characteristics)
        {
            Rectangle characteristic = new Rectangle(x + 15, nextLevelTop, 180, 60);
            items.Add(new Item(value, characteristic, true));
            Point characteristicTop = new Point(characteristic.Left + 90, characteristic.Top);
            edges.Add(new Edge(bottom, characteristicTop));
            x += WidthStep;
        }

        foreach (TreeObject child in obj.Children)
        {
            Point childTop = LayoutObject(child, x, nextLevelTop);
            edges.Add(new Edge(bottom, childTop));
            x += CountColumns(child) * WidthStep;
        }

        return new Point(bounds.Left + bounds.Width / 2, bounds.Top);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        Graphics g = e.Graphics;

        g.TranslateTransform(AutoScrollPosition.X, AutoScrollPosition.Y);
        Pen line = new Pen(Color.SlateGray, 1.5f);

        foreach (Edge edge in edges)
        {
            g.DrawLine(line, edge.From, edge.To);
        }

        foreach (Item item in items)
        {
            DrawItem(g, item, line);
        }

        if (items.Count == 0)
        {
            g.DrawString("Создайте модель для отображения схемы.", Font, Brushes.Black, 25, 25);
        }
    }

    private void DrawItem(Graphics g, Item item, Pen line)
    {
        if (item.Characteristic)
        {
            g.FillRectangle(Brushes.Honeydew, item.Bounds);
            g.DrawRectangle(line, item.Bounds);
        }
        else
        {
            g.FillEllipse(Brushes.AliceBlue, item.Bounds);
            g.DrawEllipse(line, item.Bounds);
        }

        StringFormat format = new StringFormat();
        format.Alignment = StringAlignment.Center;
        format.LineAlignment = StringAlignment.Center;
        format.Trimming = StringTrimming.EllipsisCharacter;

        Rectangle textArea = Rectangle.Inflate(item.Bounds, -14, -5);
        g.DrawString(item.Text, Font, Brushes.Black, textArea, format);
    }
}
