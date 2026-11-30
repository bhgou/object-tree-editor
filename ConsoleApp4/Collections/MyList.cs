using System.Collections;
namespace ConsoleApp4.Collections;
public class ListItem<T>
{
    public T Value { get; set; }
    public ListItem<T> Next { get; set; }
}

public class MyList<T> : IEnumerable<T>
{
    ListItem<T> head;
    ListItem<T> tail;

    public int Count { get; private set; }

    public void Add(T value)
    {
        var item = new ListItem<T> { Value = value, Next = null };

        if (head == null)
        {
            head = tail = item;
        }
        else
        {
            tail.Next = item;
            tail = item;
        }

        Count++;
    }

    public bool Remove(T value)
    {
        ListItem<T> prev = null;
        var current = head;

        while (current != null)
        {
            if (Equals(current.Value, value))
            {
                if (prev == null)
                {
                    head = current.Next;
                }
                else
                {
                    prev.Next = current.Next;
                }

                if (current == tail)
                    tail = prev;

                Count--;
                return true;
            }

            prev = current;
            current = current.Next;
        }

        return false;
    }

    public IEnumerator<T> GetEnumerator()
    {
        var current = head;
        while (current != null)
        {
            yield return current.Value;
            current = current.Next;
        }
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}
