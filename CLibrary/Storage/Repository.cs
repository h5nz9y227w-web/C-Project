using CLibrary.Models;

namespace CLibrary.Storage;

public abstract class Repository<T> where T : Entity
{
    private readonly JsonStore<T> _store;

    protected readonly List<T> Items;

    protected Repository(string fileName)
    {
        _store = new JsonStore<T>(fileName);
        Items = _store.Load();
    }

    public IReadOnlyList<T> All => Items;

    public int Count => Items.Count;

    public T? Get(int id) => Items.FirstOrDefault(x => x.Id == id);

    public void Add(T item)
    {
        item.Id = Items.Count == 0 ? 1 : Items.Max(x => x.Id) + 1;
        Items.Add(item);
        Save();
    }

    public bool Remove(int id)
    {
        T? item = Get(id);
        if (item == null)
            return false;

        Items.Remove(item);
        Save();
        return true;
    }

    protected void Save() => _store.Save(Items);
}
