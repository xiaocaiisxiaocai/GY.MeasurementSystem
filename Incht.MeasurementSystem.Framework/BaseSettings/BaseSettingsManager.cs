using Incht.Common.Utility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Incht.MeasurementSystem.Framework.BaseSettings
{
    public static class BaseSettingsManager
    {
        public static T Get<T>() where T : class, IBaseSetting, new()
        {
            lock (typeof(T))
            {
                if (Singleton<T>.Instance == null)
                    Singleton<T>.Instance = new T();
            }
            return Singleton<T>.Instance;
        }

        public static void Clear<T>() where T : class, IBaseSetting, new()
        {
            Singleton<T>.Instance = null;
        }

    }
}
