using System;

namespace Events
{
    public class Program
    {
        static void Main()
        {
            CustomTaskAssignmentManager customeTaskManager = new CustomTaskAssignmentManager();

            customeTaskManager.AssignTask("Complete project report");
        }
    }
}
