using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Observer
{
    internal class TemperatureObserver
        : IObserver
    {
        public void Update(ISubject subject)
        {
            Console.WriteLine("Temperature has changed!");

            if (subject is WeatherService weatherService)
            {
                Console.WriteLine("Temperature was " + weatherService.Temperature);
            }
        }
    }
}
