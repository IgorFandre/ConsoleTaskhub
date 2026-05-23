using System.Text;
using System.Text.Json;

// сохранение в файл через json
public class JsonStorage : IDisposable {
    private string path;
    private FileStream? fs;

    public JsonStorage(string filePath) {
        path = filePath;
    }

    public async Task SaveAsync(List<TaskItem> tasks) {
        string json = JsonSerializer.Serialize(tasks);
        byte[] data = Encoding.UTF8.GetBytes(json);

        fs = new FileStream(path, FileMode.Create, FileAccess.Write);
        await fs.WriteAsync(data, 0, data.Length);
        fs.Close();
        fs = null;
    }

    public async Task<List<TaskItem>> LoadAsync() {
        if (!File.Exists(path)) {
            return new List<TaskItem>();
        }

        fs = new FileStream(path, FileMode.Open, FileAccess.Read);
        byte[] buf = new byte[fs.Length];
        await fs.ReadAsync(buf, 0, buf.Length);
        fs.Close();
        fs = null;

        string json = Encoding.UTF8.GetString(buf);
        if (json == "") return new List<TaskItem>();

        List<TaskItem>? res = JsonSerializer.Deserialize<List<TaskItem>>(json);
        if (res == null) return new List<TaskItem>();
        return res;
    }

    public void Dispose() {
        // на случай если упали посреди записи
        if (fs != null) {
            fs.Close();
            fs = null;
        }
    }
}
