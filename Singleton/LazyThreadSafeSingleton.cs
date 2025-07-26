namespace Singleton
{
     class LazyThreadSafeSingleton
    {
        // Lazy is thread safe
        private static readonly Lazy<LazyThreadSafeSingleton> _lazy =
            new(() => new LazyThreadSafeSingleton());

        private LazyThreadSafeSingleton() 
        { }

        public static LazyThreadSafeSingleton Instance => _lazy.Value;
    }
}
