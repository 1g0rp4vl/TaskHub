namespace TaskHub;

public class Repository<T>
{
    private readonly List<T> items = new();

    public List<T> Items => items;

    public void Add(T item) => items.Add(item);

    public bool Remove(T item) => items.Remove(item);

    public void SetItems(List<T> newItems)
    {
        items.Clear();
        items.AddRange(newItems);
    }
}
