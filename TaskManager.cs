namespace TaskHub;

public delegate bool TaskFilter(HubTask task);

public class TaskManager
{
    private readonly Repository<HubTask> repository = new();
    private int nextId = 1;

    public List<HubTask> Tasks => repository.Items;

    public void Add(HubTask task)
    {
        task.Id = nextId++;
        repository.Add(task);
    }

    public bool Delete(int id)
    {
        var task = FindById(id);
        return task != null && repository.Remove(task);
    }

    public HubTask? FindById(int id)
    {
        return Tasks.FirstOrDefault(task => task.Id == id);
    }

    public List<HubTask> Filter(TaskFilter filter)
    {
        return Tasks.Where(task => filter(task)).ToList();
    }

    public void Load(List<HubTask> tasks)
    {
        repository.SetItems(tasks);
        nextId = Tasks.Count == 0 ? 1 : Tasks.Max(task => task.Id) + 1;
    }

    public Dictionary<Priority, int> GetPriorityStats()
    {
        return Enum.GetValues<Priority>().ToDictionary(
            priority => priority,
            priority => Tasks.Count(task => task.Priority == priority));
    }
}
