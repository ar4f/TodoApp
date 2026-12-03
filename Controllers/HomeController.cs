using Microsoft.AspNetCore.Mvc;
using TodoApp.Services;

namespace TodoApp.Controllers;

public class HomeController : Controller
{
    private readonly TodoService _todos;

    public HomeController(TodoService todos)
    {
        _todos = todos;
    }

    // Главная страница: список дел
    public IActionResult Index()
    {
        return View(_todos.GetActive());
    }

    // Страница корзины
    public IActionResult Trash()
    {
        return View(_todos.GetTrash());
    }

    [HttpPost]
    public IActionResult Add(string title)
    {
        if (!string.IsNullOrWhiteSpace(title))
            _todos.Add(title.Trim());
        return RedirectToAction("Index");
    }

    [HttpPost]
    public IActionResult Toggle(int id)
    {
        _todos.Toggle(id);
        return RedirectToAction("Index");
    }

    [HttpPost]
    public IActionResult Delete(int id)
    {
        _todos.MoveToTrash(id);
        return RedirectToAction("Index");
    }

    [HttpPost]
    public IActionResult Restore(int id)
    {
        _todos.Restore(id);
        return RedirectToAction("Trash");
    }

    [HttpPost]
    public IActionResult DeleteForever(int id)
    {
        _todos.DeleteForever(id);
        return RedirectToAction("Trash");
    }

    [HttpPost]
    public IActionResult EmptyTrash()
    {
        _todos.EmptyTrash();
        return RedirectToAction("Trash");
    }
}
