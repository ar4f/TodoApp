namespace TodoApp.Models;

// Одно дело в списке
public class TodoItem
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public bool IsDone { get; set; }      // выполнено или нет
    public bool IsDeleted { get; set; }   // true = лежит в корзине
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
