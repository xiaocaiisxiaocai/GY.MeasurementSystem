using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Incht.WinForm.MeasurementSystem
{
    static class UIHelper
    {
        public static void ComplateSerialPortBaudRate(IList<KeyValuePair<int, string>> baudRateSource)
        {
            baudRateSource.Add(new KeyValuePair<int, string>(75, "BaudRate 75"));
            baudRateSource.Add(new KeyValuePair<int, string>(110, "BaudRate 110"));
            baudRateSource.Add(new KeyValuePair<int, string>(150, "BaudRate 150"));
            baudRateSource.Add(new KeyValuePair<int, string>(300, "BaudRate 300"));
            baudRateSource.Add(new KeyValuePair<int, string>(600, "BaudRate 600"));
            baudRateSource.Add(new KeyValuePair<int, string>(1200, "BaudRate 1200"));
            baudRateSource.Add(new KeyValuePair<int, string>(2400, "BaudRate 2400"));
            baudRateSource.Add(new KeyValuePair<int, string>(4800, "BaudRate 4800"));
            baudRateSource.Add(new KeyValuePair<int, string>(9600, "BaudRate 9600"));
            baudRateSource.Add(new KeyValuePair<int, string>(14400, "BaudRate 14400"));
            baudRateSource.Add(new KeyValuePair<int, string>(19200, "BaudRate 19200"));
            baudRateSource.Add(new KeyValuePair<int, string>(28800, "BaudRate 28800"));
            baudRateSource.Add(new KeyValuePair<int, string>(38400, "BaudRate 38400"));
            baudRateSource.Add(new KeyValuePair<int, string>(56000, "BaudRate 56000"));
            baudRateSource.Add(new KeyValuePair<int, string>(57600, "BaudRate 57600"));
            baudRateSource.Add(new KeyValuePair<int, string>(115200, "BaudRate 115200"));
            baudRateSource.Add(new KeyValuePair<int, string>(12800, "BaudRate 128000"));
            baudRateSource.Add(new KeyValuePair<int, string>(230400, "BaudRate 230400"));
            baudRateSource.Add(new KeyValuePair<int, string>(256000, "BaudRate 256000"));
        }

        public static void ComplateSerialPortNames(IList<KeyValuePair<string, string>> namesSource)
        {
            var ports = System.IO.Ports.SerialPort.GetPortNames().Select(
             p => new KeyValuePair<string, string>(p, p)).ToList();
            foreach (var port in ports)
            {
                namesSource.Add(port);
            }
        }
    }
}
