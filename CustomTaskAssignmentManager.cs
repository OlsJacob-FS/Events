namespace Events
{
    public class CustomTaskAssignmentManager : TaskAssignmentHandler
    {
        protected override void OnTaskAssigned(OfficeTask task)
        {
            Console.WriteLine("Custom logic before task assignment");
            base.OnTaskAssigned(task);
            Console.WriteLine("Custom logic after task assignment");
        }

        public void CustomTaskHandler(object sender, OfficeTask task)
        {
            Console.WriteLine($"New task Assigned: {task.TaskName}.");
        }

        public CustomTaskAssignmentManager()
        {
            TaskAssigned += CustomTaskHandler;
        }
    }
}


