using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace TaskList
{
    internal class TaskService
    {
        // methods:
        //Build a TaskList console app with a menu: add, list, complete, delete.

        private List<TaskItem> tasks = new List<TaskItem>();
        private int nextId;
        private string filePath;
        public TaskService()
        {
            string projectDirectory = Directory.GetCurrentDirectory();
            string dataDirectory = Path.Combine(projectDirectory, "Data");
            Directory.CreateDirectory(dataDirectory);
            filePath = Path.Combine(dataDirectory, "Task.json");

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
            //if (!File.Exists(filePath))
            //{
            //    // tasks = new List<TaskItem>();
            //    return;
            //}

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

        public void AddTask(string title)
        {
            tasks.Add(new TaskItem(nextId, title));

            SaveTasks();
            nextId++;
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
