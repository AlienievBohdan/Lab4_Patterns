using System;
using System.Collections.Generic;

namespace Lab4_Patterns
{
    public interface IObserver
    {
        void Update(int currentSteps, int goal);
    }

    public class User : IObserver
    {
        private string _name;
        public User(string name) => _name = name;

        public void Update(int currentSteps, int goal)
        {
            int left = goal - currentSteps;
            Console.WriteLine($"\n[Сповіщення для {_name}]:");
            Console.WriteLine($"Пройдено: {currentSteps} з {goal}. Залишилося: {(left > 0 ? left : 0)} кроків.");
        }
    }

    public class FitnessDataService
    {
        private List<IObserver> _observers = new List<IObserver>();
        private int _currentSteps = 0;
        private int _stepGoal = 0;

        public void Subscribe(IObserver observer) => _observers.Add(observer);

        public void SetGoal(int goal) { _stepGoal = goal; Notify(); }

        public void AddSteps(int steps)
        {
            _currentSteps += steps;
            Console.WriteLine($"Додано {steps} кроків.!");
            Notify();
        }

        public int GetSteps() => _currentSteps;
        public int GetGoal() => _stepGoal;

        private void Notify()
        {
            foreach (var observer in _observers)
                observer.Update(_currentSteps, _stepGoal);
        }
    }
}