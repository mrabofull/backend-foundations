using System;
using System.Text.Json.Serialization;
using System.Threading.Channels;

namespace TaskList
{
    internal class TaskItem
    {
        public int Id { get; }
        public string Title { get; }
        [JsonInclude] // tells the deserializer it may use the private setter
        public bool IsDone { get; private set; } // anyone can read it, only TaskItem can change it
        [JsonInclude]
        public DateTime CreatedAtUtc { get; private set; } = DateTime.UtcNow;

        public TaskItem(int id, string title)
        {
            Id = id;
            Title = title;
        }

        // When System.Text.Json loads a task, it creates the object and then fills in the values. By default it only uses public setters
        // To solve it we either do another constructor with [JsonConstructor] or we add [JsonInclude] to IsDone and CreatedAtUtc and we add a private set to CreatedAtUtc

        //[JsonConstructor]
        //public TaskItem(int id, string title, bool isDone, DateTime createdAtUtc)
        //{
        //    Id = id;
        //    Title = title;
        //    IsDone = isDone;
        //    CreatedAtUtc = createdAtUtc;
        //}

        public void Complete() => IsDone = true; // Expression-bodied method (Expression-bodied member is the general term. It covers several kinds of class members)

        //public void Complete1()
        //{
        //    IsDone = true;
        //}

        public override string ToString()
        {
            return $"Id: {Id}, Title: {Title}, IsDone: {IsDone}, Creation Date in UTC: {CreatedAtUtc}";
        }
    }
}
