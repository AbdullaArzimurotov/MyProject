using Lab.Interfaces;

namespace Module.Core;

public class ToDoListManager : IToDoListManager
{
    private readonly List<(int Id, string Desc, bool Done)> _tasks = new();
    private int _nextId = 1;

    public void AddTask(string description)
    {
        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Description cannot be empty");
        _tasks.Add((_nextId++, description, false));
    }

    public void RemoveTask(int id)
    {
        var task = _tasks.FirstOrDefault(t => t.Id == id);
        if (task != default) _tasks.Remove(task);
    }

    public void MarkTaskAsCompleted(int id)
    {
        var i = _tasks.FindIndex(t => t.Id == id);
        if (i >= 0 && !_tasks[i].Done)
            _tasks[i] = (_tasks[i].Id, _tasks[i].Desc, true);
    }

    public string[] GetTasks()
    {
        return _tasks.Select(t =>
            $"{t.Id}. {t.Desc} [{(t.Done ? "Выполнена" : "Не выполнена")}]"
        ).ToArray();
    }
}
