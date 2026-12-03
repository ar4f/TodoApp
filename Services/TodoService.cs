using System.Text.Json;
using TodoApp.Models;

namespace TodoApp.Services;

// Вся логика работы со списком дел: хранение в файле + действия
public class TodoService
{
    private const string FilePath = "todos.json";
    private List<TodoItem> _items;

    public TodoService()
    {
        _items = Load();
    }

    // Дела, которые не в корзине
    public List<TodoItem> GetActive() =>
        _items.Where(t => !t.IsDeleted).OrderBy(t => t.IsDone).ThenByDescending(t => t.CreatedAt).ToList();

    // Дела в корзине
    public List<TodoItem> GetTrash() =>
        _items.Where(t => t.IsDeleted).ToList();

    public void Add(string title)
    {
        int newId = _items.Count == 0 ? 1 : _items.Max(t => t.Id) + 1;
        _items.Add(new TodoItem { Id = newId, Title = title });
        Save();
    }

    // Отметить выполненным / вернуть обратно
    public void Toggle(int id)
    {
        var item = _items.FirstOrDefault(t => t.Id == id);
        if (item != null) { item.IsDone = !item.IsDone; Save(); }
    }

    // Переместить в корзину
    public void MoveToTrash(int id)
    {
        var item = _items.FirstOrDefault(t => t.Id == id);
        if (item != null) { item.IsDeleted = true; Save(); }
    }

    // Достать из корзины
    public void Restore(int id)
    {
        var item = _items.FirstOrDefault(t => t.Id == id);
        if (item != null) { item.IsDeleted = false; Save(); }
    }

    // Удалить совсем
    public void DeleteForever(int id)
    {
        _items.RemoveAll(t => t.Id == id);
        Save();
    }

    // Очистить корзину
    public void EmptyTrash()
    {
        _items.RemoveAll(t => t.IsDeleted);
        Save();
    }

    private List<TodoItem> Load()
    {
        if (!File.Exists(FilePath)) return new List<TodoItem>();
        string json = File.ReadAllText(FilePath);
        return JsonSerializer.Deserialize<List<TodoItem>>(json) ?? new List<TodoItem>();
    }

    private void Save()
    {
        string json = JsonSerializer.Serialize(_items, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(FilePath, json);
    }
}
