namespace Strategy
{
    // Strategy - позволяет определить семейство алгоритмов, инкапсулировать каждый из них и делать их взаимозаменяемыми.
    //    По сути вместо жесткой завязки на какие то классы сервисов внутри какого то клиента мы можем вынести
    //    интерфейс сервиса и использовать его внутри клиента, это позволит подставлять разные реализации не затрагивая
    //    код внутри клиента.

    // Пример в дотнете Array.Sort(Array array, IComparer? comparer) итд
    internal class Program
    {
        static void Main(string[] args)
        {
            var printer = new Printer(new BlackAndWhitePrintStrategy());

            printer.PrintDocument();

            printer.SetPrintStrategy(new ColorPrintStrategy());

            printer.PrintDocument();
        }
    }
}
