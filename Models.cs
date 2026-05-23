namespace TaskHub;

public enum Priority
{
    Low = 1,
    Medium,
    High
}

public enum HubTaskStatus
{
    New = 1,
    InProgress,
    Done
}

public class HubTask
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public Priority Priority { get; set; }
    public DateTime Deadline { get; set; }
    public HubTaskStatus Status { get; set; }

    public bool IsOverdue => Status != HubTaskStatus.Done && Deadline < DateTime.Now;

    public override string ToString()
    {
        return $"{Id}. {Title} | {Priority} | {Status} | deadline: {Deadline:g}\n   {Description}";
    }
}
