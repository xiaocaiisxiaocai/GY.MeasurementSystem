using System;
using System.Linq;
using Incht.Windows;

namespace Incht.MeasurementSystem.InstrumentService
{
    static class Program
    {
        /// <summary>
        /// 应用程序的主入口点。
        /// </summary>
        [STAThread]
        static void Main(string[] args)
        {
            if (args.Contains("client"))
                AppFramework.OpenMainForm<PointTestShare.FormTestClient>(false);
            else
                AppFramework.OpenMainForm<PointTestShare.FormTestServer>(false);
        }
    }
}
