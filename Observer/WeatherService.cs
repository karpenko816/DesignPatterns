using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Observer
{
    internal class WeatherService
        : ISubject
    {
        private readonly List<IObserver> _observers = [];

        private int _temperature;

        public int Temperature { 
            get 
            { 
                return _temperature; 
            } 
            set 
            {
                _temperature = value;
                Notify();
            } 
        }

        public void AddObserver(IObserver observer)
        {
            _observers.Add(observer);
        }

        public void Notify()
        {
            _observers.ForEach(x => x.Update(this));
        }

        public void RemoveObserver(IObserver observer)
        {
            _observers.Remove(observer);
        }
    }
}
