namespace Observer
{
    // Observer - создаёт механизм подписки, позволяющий одним объектам следить и реагировать на события, происходящие в других объектах.
    //Есть обозреватель IObserver и у него есть какой то метод - обработчик.Есть объект который публикует событие.У него приватный
    //лист обсерверов и методы Add Remove чтоб их добавлять\удалять, а также метод Notify в котором и дергается тот
    //самый метод всех обозревателей.
    //В.NET — event, IObservable<T>, IObserver<T>.
    internal class Program
    {
        static void Main(string[] args)
        {
            var service = new WeatherService();
            var observer = new TemperatureObserver();

            service.AddObserver(observer);

            service.Temperature = 45;
        }
    }
}
