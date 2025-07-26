namespace Singleton
{
    public class ThreadSafeSingleton
    {
        private static ThreadSafeSingleton _instance;
        private static object _locker = new object();

        private ThreadSafeSingleton()
        {
        }

        // Thread safe implementation
        public static ThreadSafeSingleton Instance 
        {
            get 
            {
                lock (_locker) 
                {
                    if (_instance == null)
                        _instance = new ThreadSafeSingleton();

                    return _instance;
                }
            }
        }
    }
}
