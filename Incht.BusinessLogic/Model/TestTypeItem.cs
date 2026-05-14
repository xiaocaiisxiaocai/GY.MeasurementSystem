using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Incht.BusinessLogic.Model
{
    /// <summary>
    /// 测试类型项目
    /// </summary>
    public class TestTypeItem
    {
        /// <summary>
        /// ID
        /// </summary>
        public string ID { set; get; }
        /// <summary>
        /// 名称
        /// </summary>
        public string Name { set; get; }
        /// <summary>
        /// 描述
        /// </summary>
        public string Description { set; get; }
        
        /// <summary>
        /// 类型
        /// </summary>
        public Type TestDataType { set; get; }

    }
}
