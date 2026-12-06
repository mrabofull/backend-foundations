using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace TaskList
{
    public class TaskService
    {
        // methods:
        //Build a TaskList console app with a menu: add, list, complete, delete.

        private List<TaskItem> tasks = new List<TaskItem>();
        private int nextId;
        private string filePath;

        // dependency injection:
        // a class receives what it depends on instead of creating it itself. It makes code testable.
        // public TaskService(string filepath) instead of having a public TaskService() and creating the path in the service
        public TaskService(string filePath)
        {
            this.filePath = filePath;

            LoadTasks();
            if (tasks.Count > 0)
            {
                nextId = tasks.Max(ti => ti.Id) + 1;
            }
            else
            {
                nextId = 1;
            }
        }

        private void LoadTasks()
        {
            if (!File.Exists(filePath))
            {
                // tasks = new List<TaskItem>();
                return;
            }

            string content = File.ReadAllText(filePath);
            tasks = JsonSerializer.Deserialize<List<TaskItem>>(content)?? new List<TaskItem>(); // ?? is called the null-coalescing operator. It checks whether the expression on its left is null.
            // if [] JsonSerializer.Deserialize<List<TaskItem>>(content); returns Empty List, if the value is null it returns null
        }

        private void SaveTasks()
        {
            string tasksJson = JsonSerializer.Serialize(tasks);
            File.WriteAllText(filePath, tasksJson);
        }
        public IReadOnlyCollection<TaskItem> GetAllTasks()
        {
            return tasks.AsReadOnly();
        }

        public bool AddTask(string title)
        {
            if (!string.IsNullOrEmpty(title))
            {
                tasks.Add(new TaskItem(nextId, title));

                SaveTasks();
                nextId++;
                return true;
            }

            return false;

        }

        public bool CompleteTask(int id)
        {
            int taskIndex = tasks.FindIndex(i => i.Id == id);

            if (taskIndex >= 0)
            {
                tasks[taskIndex].Complete();
                SaveTasks();
                return true;
            }

            return false;
        }

        public bool DeleteTask(int id)
        {
            int taskIndex = tasks.FindIndex(i => i.Id == id);
            
            if (taskIndex >= 0)
            {
                tasks.RemoveAt(taskIndex);
                SaveTasks();
                return true;
            }

            return false;
        }
    }
}
