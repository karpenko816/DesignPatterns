namespace Singleton
{
    // Singleton — это порождающий паттерн проектирования, который гарантирует, 
    // что у класса есть только один экземпляр, и предоставляет глобальную точку доступа к нему.
    // ⚠️ Важно понимать про потоки и Lazy<T>.
    // В.NET применяется в DI (AddSingleton), HttpClientFactory, логгеры и пр.
    internal class Program
    {
        static async Task Main(string[] args)
        {
            // var ctorInstance = new Singleton(); Error!
            var singleton_1 = Singleton.Instance;
            var singleton_2 = Singleton.Instance;

            // The same instance
            Console.Write("Singletons are equal by reference - ");
            Console.WriteLine(singleton_1.Equals(singleton_2));

            // var ctorInstance = new ThreadSafeSingleton(); Error
            var threadSafeInstance_1 = Task.Run(() => { return ThreadSafeSingleton.Instance; });
            var threadSafeInstance_2 = Task.Run(() => { return ThreadSafeSingleton.Instance; });

            await Task.WhenAll(threadSafeInstance_1, threadSafeInstance_2);

            // The same instance
            Console.Write("Singletons are equal by reference - ");
            Console.WriteLine(threadSafeInstance_1.Result.Equals(threadSafeInstance_2.Result));

            // var ctorInstance = new LazyThreadSafeSingleton(); Error
            var lazyThreadSafeInstance_1 = Task.Run(() => { return LazyThreadSafeSingleton.Instance; });
            var lazyThreadSafeInstance_2 = Task.Run(() => { return LazyThreadSafeSingleton.Instance; });

            await Task.WhenAll(lazyThreadSafeInstance_1, lazyThreadSafeInstance_2);

            // The same instance
            Console.Write("Singletons are equal by reference - ");
            Console.WriteLine(lazyThreadSafeInstance_1.Result.Equals(lazyThreadSafeInstance_2.Result));
        }
    }
}
