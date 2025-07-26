namespace Singleton
{
    public class Singleton
    {
        private static Singleton _instance;

        // Restrict creation of the instance from outside
        private Singleton()
        {
        }

        // Thread issue: multiple threads at the same time could call this and
        // create many instances at the same time
        public static Singleton Instance 
        {
            get 
            {
                if (_instance == null)
                    _instance = new Singleton();

                return _instance;
            }
        }
    }
}
