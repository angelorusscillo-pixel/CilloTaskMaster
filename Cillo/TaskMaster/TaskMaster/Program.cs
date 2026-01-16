using System;

namespace TaskMaster
{

    struct TaskPriority
    {
        public int PriorityLevel;
    }

    class UserTask
    {
        public string TaskTitle { get; set; }
        public TaskPriority Priority { get; set; }
    }

    class Program
    {
        static void Main(string[] args)
        {
            TaskPriority taskPriority = new TaskPriority
            {
                PriorityLevel = 1
            };

            UserTask userTask = new UserTask
            {
                TaskTitle = "Complete Programming Assignment",
                Priority = taskPriority
            };

            Console.WriteLine($"Task Title: {userTask.TaskTitle}");
            Console.WriteLine($"Task Priority Level: {userTask.Priority.PriorityLevel}");
        }
    }
}