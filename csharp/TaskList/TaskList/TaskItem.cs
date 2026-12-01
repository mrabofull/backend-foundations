using System;
using System.Threading.Channels;

namespace TaskList
{
    internal class TaskItem
    {
        public int Id { get; }
        public string Title { get; } 
        public bool IsDone { get; private set; } // anyone can read it, only TaskItem can change it
        public DateTime CreatedAtUtc { get; } = DateTime.UtcNow;

        public TaskItem(int id, string title)
        {
            Id = id;
            Title = title;
        }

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
