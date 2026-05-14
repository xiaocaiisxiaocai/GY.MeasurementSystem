using Incht.Windows.Mvvm;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;

namespace Incht.BusinessLogic.ViewModel
{
    /// <summary>
    /// 数据连接模型
    /// </summary>
    public class DatabaseModel : NotifyModel
    {
        [Display(Name = "服务器数据连接"), Required(ErrorMessage = "{0}不能为空")]
        public virtual string ConnectionString { set; get; }

        [Display(Name = "数据连接设置"), Required(ErrorMessage = "{0}不能为空")]
        public virtual string Provider { set; get; }

        [Display(Name = "服务器数据连接例子"), Required]
        public virtual string ConnectionStringDemo { set; get; } = "Data Source=server;Initial Catalog=db;User ID=test;Password=test;";

        [Display(Name = "测试原始数据保存方式")]
        public virtual int SaveDataType { set; get; }

        [Display(Name = "文件服务器地址"), Required(ErrorMessage = "{0}不能为空")]
        public virtual string FtpServer { set; get; }

        [Display(Name = "文件服务器端口"), Required(ErrorMessage = "{0}不能为空"), Range(1, 65535, ErrorMessage = "{0}只能介乎{1}和{2}之间")]
        public virtual int FtpPort { set; get; }

        [Display(Name = "文件服务器帐号"), Required(ErrorMessage = "{0}不能为空")]
        public virtual string FtpUserName { set; get; }

        [Display(Name = "文件服务器密码"), Required(ErrorMessage = "{0}不能为空")]
        public virtual string FtpPassword { set; get; }
    }
}
