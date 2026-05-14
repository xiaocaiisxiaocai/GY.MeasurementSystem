using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Incht.MeasurementSystem.Instruments.ShareScheduler
{
    /// <summary>
    /// 命令
    /// </summary>
    public class CommandRequestAttribute : Attribute
    {
        /// <summary>
        /// 命令名称
        /// </summary>
        public string Command { set; get; }
        /// <summary>
        /// 构造
        /// </summary>
        /// <param name="command"></param>
        public CommandRequestAttribute(string command)
        {
            Command = command;
        }
    }
}
