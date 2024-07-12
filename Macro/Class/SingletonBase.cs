using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Macro
{
    public abstract class SingletonBase<T> where T : SingletonBase<T>, new()
    {
        private static Lazy<T> lazyInstance = null;

        public static T Instance
        {
            get
            {
                if (Exists() == false)
                {
                    var instance = new T();
                    lazyInstance = new Lazy<T>(() => instance);
                }

                return lazyInstance.Value;
            }
        }
        public static bool Exists()
        {
            return lazyInstance != null && lazyInstance.IsValueCreated;
        }
        public static void ClearInstance()
        {
            lazyInstance = null;
        }
    }
}
