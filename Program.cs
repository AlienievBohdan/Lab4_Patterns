using System;
using System.Text;

namespace Lab4_Patterns
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            bool running = true;

            while (running)
            {
                Console.Clear();
                Console.WriteLine("   Патерни   ");
                Console.WriteLine("1.Менеджер завдань");
                Console.WriteLine("2.Платіжна система");
                Console.WriteLine("3.Фітнес-трекер");
                Console.WriteLine("0.Вихід");
                Console.Write("\nОберіть патерн: ");

                switch (Console.ReadLine())
                {
                    case "1": RunSingletonMenu(); break;
                    case "2": RunAdapterMenu(); break;
                    case "3": RunObserverMenu(); break;
                    case "0": running = false; break;
                }
            }
        }

        static void RunSingletonMenu()
        {
            while (true)
            {
                Console.WriteLine("\n--- Менеджер завдань ---");
                Console.WriteLine("1. Додати завдання\n2. Виконати завдання\n3. Список невиконаних\n4. Список виконаних\n0. Назад");
                var choice = Console.ReadLine();
                if (choice == "0") break;

                if (choice == "1") { Console.Write("Назва: "); TaskManager.Instance.AddTask(Console.ReadLine()); }
                if (choice == "2")
                {
                    var pending = TaskManager.Instance.GetPendingTasks();
                    for (int i = 0; i < pending.Count; i++) Console.WriteLine($"{i}. {pending[i]}");
                    Console.Write("Оберіть номер: ");
                    if (int.TryParse(Console.ReadLine(), out int idx) && idx < pending.Count)
                        TaskManager.Instance.CompleteTask(pending[idx]);
                }
                if (choice == "3") TaskManager.Instance.ShowTasks(false);
                if (choice == "4") TaskManager.Instance.ShowTasks(true);
            }
        }

        static PaymentAdapter adapter = new PaymentAdapter();
        static void RunAdapterMenu()
        {
            while (true)
            {
                Console.WriteLine("\n--- Платіжна система ---");
                Console.WriteLine("1. Нова транзакція\n2. Історія та повтор\n0. Назад");
                var choice = Console.ReadLine();
                if (choice == "0") break;

                if (choice == "1")
                {
                    Console.Write("Назва: "); string t = Console.ReadLine();
                    Console.Write("Сума: "); double s = double.Parse(Console.ReadLine());
                    adapter.ProcessPayment(t, s);
                }
                if (choice == "2")
                {
                    for (int i = 0; i < adapter.History.Count; i++)
                        Console.WriteLine($"{i}. {adapter.History[i].Title} - {adapter.History[i].Amount} USD");
                    Console.Write("Оберіть номер для повтору: ");
                    if (int.TryParse(Console.ReadLine(), out int idx) && idx < adapter.History.Count)
                        adapter.ProcessPayment(adapter.History[idx].Title, adapter.History[idx].Amount);
                }
            }
        }

        static FitnessDataService fitness = new FitnessDataService();
        static void RunObserverMenu()
        {
            if (fitness.GetGoal() == 0) fitness.Subscribe(new User("Богдан"));
            while (true)
            {
                Console.WriteLine("\n--- Фітнес-трекер ---");
                Console.WriteLine("1. Встановити ціль\n2. Додати кроки\n3. Статистика\n0. Назад");
                var choice = Console.ReadLine();
                if (choice == "0") break;

                if (choice == "1") { Console.Write("Ціль кроків: "); fitness.SetGoal(int.Parse(Console.ReadLine())); }
                if (choice == "2") { Console.Write("Скільки пройшли: "); fitness.AddSteps(int.Parse(Console.ReadLine())); }
                if (choice == "3")
                {
                    Console.WriteLine($"Всього кроків: {fitness.GetSteps()}");
                    Console.WriteLine($"Залишилось до цілі: {Math.Max(0, fitness.GetGoal() - fitness.GetSteps())}");
                }
            }
        }
    }
}