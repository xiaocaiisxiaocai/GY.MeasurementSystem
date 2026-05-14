using Incht.Common.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Incht.MeasurementSystem.Instruments.ShareScheduler.Communication.Command
{
    /// <summary>
    /// 命令信息
    /// </summary>
    public class CommandData<T> where T : class, new()
    {
        public string CommandName { set; get; }
        public T CommandParam { set; get; }
        
        /// <summary>
        /// 解析命令
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        public static CommandData<T> Deserialize(string command)
        {
            var data = default(CommandData<T>);
            try
            {
                data = command.FromJsonString<CommandData<T>>();
            }
            catch
            {
            }
            return data;
        }
    }
}
