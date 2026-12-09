using System.Runtime.CompilerServices;
using System.Runtime.Intrinsics.X86;

namespace TaskList.Tests
{
    public class TaskServiceTests
    {
        //adding increases the count 
        [Fact]
        public void AddingTaskIncreaseCount()
        {
            string testFilePath = Path.Combine(
                Path.GetTempPath(),
                $"tasks-test-{Guid.NewGuid()}.json");
            try
            {
                // Path.GetTempPath() - Gets the operating system's temporary directory
                // Guid.NewGuid() - Generates a unique identifier
                // $"..." - String interpolation
                // Path.Combine() - Combines path parts safely
                // Example of a path we will get: C:\Users\User\AppData\Local\Temp\tasks-test-a82f....json
                // temporary test data or test isolation

                TaskService taskService = new TaskService(testFilePath);

                var tasksCount = taskService.GetAllTasks().Count;
                // List<T> -> .Count
                // Arrays -> .Length
                // IEnumerable<T> -> .Count() (LINQ extension method)

                taskService.AddTask("TestTask");
                var updatedTasksCount = taskService.GetAllTasks().Count;

                Assert.Equal(tasksCount + 1, updatedTasksCount);
            }
            finally
            {
                File.Delete(testFilePath);
                // File.Delete() does not throw an exception if the file doesn't exist.
            }
        }

        //complete sets IsDone
        [Fact]
        public void IsDoneGetsUpdatedToTrue()
        {
            string testFilePath = Path.Combine(
                            Path.GetTempPath(),
                            $"tasks-test-{Guid.NewGuid()}.json");
            try
            {
                TaskService taskService = new TaskService(testFilePath);
                taskService.AddTask("TestTask");
                taskService.CompleteTask(1);
                // List<T> preserves the order in which you add items.
                bool isDone = taskService.GetAllTasks().ElementAt(0).IsDone;
                // GetAllTasks() returns an IReadOnlyCollection<TaskItem>, because of that we cannot use [0] directly.
                // IReadOnlyCollection<T> provides:
                // Count - number of elements.
                // Enumeration (foreach) - iterate through elements.
                // No indexer ([]) - you cannot access elements by position.
                // The solution to getting a spcific element is:
                // ElementAt() (LINQ)
                // Convert to a list .ToList()

                Assert.True(isDone);
            }
            finally
            {
                File.Delete(testFilePath);
            }
        }

        [Fact]
        //completing an unknown id fails cleanly
        public void CompletingAnUnkownIdFails()
        {
            string testFilePath = Path.Combine(
                Path.GetTempPath(),
                $"tasks-test-{Guid.NewGuid()}.json");
            try
            {
                TaskService taskService = new TaskService(testFilePath);
                bool result = taskService.CompleteTask(2425);
                Assert.False(result);
            }
            finally
            {
                File.Delete(testFilePath);
            }
        }

        [Fact]
        //delete removes the task
        public void TaskGotRemoved()
        {
            string testFilePath = Path.Combine(
                Path.GetTempPath(),
                $"tasks-test-{Guid.NewGuid()}.json");
            try
            {
                TaskService taskService = new TaskService(testFilePath);
                taskService.AddTask("Temp task");
                var tasks = taskService.GetAllTasks();
                int taskIndex = tasks.ElementAt(0).Id;
                int tasksCount = tasks.Count;

                taskService.DeleteTask(taskIndex);
                int updatedTasksCount = taskService.GetAllTasks().Count;
                Assert.Equal(tasksCount - 1, updatedTasksCount);

                // To get the last task in List<T>:
                // [tasks.Count -1]; - if list is empty Throws exception
                // or using LINQ tasks.Last(); - if list is empty Throws exception
                // To get the last task in IReadOnlyColelction<T>
                // Using LINQ tasks.Last(); - if list is empty Throws exception
                // tasks.LastOrDefault(); // in case of an empty collection - Returns nulll for reference types
                // tasks.ElementAt(tasks.Count - 1);

                // Count is built-in property of both List<T> and IReadOnlyCollection<T>
                // Count() - LINQ Method it works with IEnumerable<T>, Lists, and IReadOnlyCollection<T>

            }
            finally
            {
                File.Delete(testFilePath);
            }
            
        }

        //an empty title is rejected
        [Fact]
        public void EmptyTaskTitleIsRejected()
        {
            string testFilePath = Path.Combine(
                Path.GetTempPath(),
                $"tasks-test-{Guid.NewGuid()}.json");
            try
            {
                TaskService taskService = new TaskService(testFilePath);
                bool passed = taskService.AddTask("");
                Assert.False(passed);
            }
            finally
            {
                File.Delete(testFilePath);
            }            
        }

        //save, then load: IsDone and CreatedAtUtc survive
        [Fact]
        public void SaveThenReLoadIsDoneAndCreatedAtUtcSurvive()
        {
            string testFilePath = Path.Combine(
                Path.GetTempPath(),
                $"tasks-test-{Guid.NewGuid()}.json");
            try
            {
                TaskService taskService = new TaskService(testFilePath);
                taskService.AddTask("Temp task");

                var firstTaskId = taskService.GetAllTasks().ElementAt(0).Id;
                taskService.CompleteTask(firstTaskId);
                var firstTask = taskService.GetAllTasks().ElementAt(0);

                Assert.True(firstTask.IsDone);
                Assert.NotEqual(default(DateTime), firstTask.CreatedAtUtc);

                TaskService taskService1 = new TaskService(testFilePath);
                var firstTaskUpdated = taskService1.GetAllTasks().ElementAt(0);

                Assert.Equal(firstTask.Id, firstTaskUpdated.Id);
                Assert.True(firstTaskUpdated.IsDone);
                Assert.Equal(firstTask.CreatedAtUtc, firstTaskUpdated.CreatedAtUtc);
            }
            finally
            {
                File.Delete(testFilePath);
            }   
        }
    }
}