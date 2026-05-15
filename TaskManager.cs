using System;
using System.Collections.Generic;
using System.Linq;

namespace Lab4_Patterns
{
    public class TaskManager
    {
        private static TaskManager _instance;
        private static readonly object _lock = new object();
        private Dictionary<string, bool> _tasks = new Dictionary<string, bool>();

        private TaskManager() { }

        public static TaskManager Instance
        {
            get
            {
                lock (_lock)
                {
                    if (_instance == null) _instance = new TaskManager();
                    return _instance;
                }
            }
        }

        public void AddTask(string task)
        {
            if (!_tasks.ContainsKey(task))
            {
                _tasks.Add(task, false);
                Console.WriteLine($"[Singleton] Завдання {task} додано.");
            }
        }

        public void CompleteTask(string task)
        {
            if (_tasks.ContainsKey(task))
            {
                _tasks[task] = true;
                Console.WriteLine($"[Singleton] Завдання '{task}' позначено як виконане.");
            }
        }

        public void ShowTasks(bool showCompleted)
        {
            var filtered = _tasks.Where(t => t.Value == showCompleted).ToList();
            string status = showCompleted ? "Виконані" : "Невиконані";
            Console.WriteLine($"\n--- {status} завдання ---");
            if (filtered.Count == 0) Console.WriteLine("Список порожній.");
            foreach (var item in filtered) Console.WriteLine($"- {item.Key}");
        }

        public List<string> GetPendingTasks() => _tasks.Where(t => !t.Value).Select(t => t.Key).ToList();
    }
}