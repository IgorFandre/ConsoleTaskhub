using System.Linq;

public interface IEntity {
    int Id { get; set; }
}

// generic репозиторий
public class Repository<T> where T : IEntity {
    private Dictionary<int, T> items = new Dictionary<int, T>();
    private int lastId = 0;

    public int Count {
        get { return items.Count; }
    }

    public int Add(T item) {
        if (item.Id == 0) {
            lastId = lastId + 1;
            item.Id = lastId;
        } else {
            // если грузим из файла - id уже стоит
            if (item.Id > lastId) lastId = item.Id;
        }
        items[item.Id] = item;
        return item.Id;
    }

    public bool Remove(int id) {
        return items.Remove(id);
    }

    public T? GetById(int id) {
        if (items.ContainsKey(id)) {
            return items[id];
        }
        return default(T);
    }

    public List<T> GetAll() {
        List<T> result = new List<T>();
        foreach (T item in items.Values) {
            result.Add(item);
        }
        return result;
    }

    public List<T> Find(Func<T, bool> predicate) {
        List<T> result = new List<T>();
        foreach (T item in items.Values) {
            if (predicate(item)) {
                result.Add(item);
            }
        }
        return result;
    }

    public void Clear() {
        items.Clear();
        lastId = 0;
    }
}
