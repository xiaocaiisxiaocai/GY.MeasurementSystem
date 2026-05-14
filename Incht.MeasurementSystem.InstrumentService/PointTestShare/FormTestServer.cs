using Incht.Common.Extensions;
using Incht.MeasurementSystem.Instruments;
using Incht.MeasurementSystem.Instruments.Communicator.SerialPorts;
using Incht.MeasurementSystem.Instruments.Communicator.TCPIP;
using Incht.MeasurementSystem.Instruments.Debug;
using Incht.MeasurementSystem.Instruments.OpticalSource;
using Incht.MeasurementSystem.Instruments.PolarizationController.UC;
using Incht.MeasurementSystem.Instruments.Router.Glsun;
using Incht.MeasurementSystem.Instruments.ShareScheduler;
using Incht.MeasurementSystem.Instruments.ShareScheduler.PointTest;
using Incht.MeasurementSystem.Instruments.SweepFramework.TunableLaserSource.UC;
using Incht.Windows;
using Incht.WinForm.MeasurementSystem;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Windows.Forms;

namespace Incht.MeasurementSystem.InstrumentService.PointTestShare
{
    public partial class FormTestServer : Form
    {
        private const string WaveLengthSettingKey = "Instrument_WaveLengthSetting";
        private const string WaveLengthIntervalSettingKey = "Instrument_WaveLengthIntervalSetting";
        private const int DefaultWaveLengthInterval = 10;

        private readonly IServerShareScheduler<PointTestServerController> server;
        private readonly InstrumentConfig[] config = new InstrumentConfig[3];

        private readonly UserControlInstrumentSetting[] userControlInstrumentSettings;
        private readonly Label labelWaveLengthInterval;
        private readonly TextBox tbWLIntervalSetting;

        private sealed class WaveLengthDelayOpticalSource : IOpticalSource
        {
            private readonly IOpticalSource inner;
            private readonly Dictionary<double, int> waveLengthIntervals;
            private readonly int defaultInterval;

            public WaveLengthDelayOpticalSource(IOpticalSource inner, Dictionary<double, int> waveLengthIntervals, int defaultInterval)
            {
                this.inner = inner;
                this.waveLengthIntervals = waveLengthIntervals ?? new Dictionary<double, int>();
                this.defaultInterval = Math.Max(0, defaultInterval);
            }

            public bool IsConnected => inner.IsConnected;

            public string ErrorString => inner.ErrorString;

            public Incht.MeasurementSystem.Instruments.ICommunicationDevice Communicator => inner.Communicator;

            public string CustomMeasurementName => inner.CustomMeasurementName;

            public string MeasurementName => inner.MeasurementName;

            public string MeasurementSerialNumber => inner.MeasurementSerialNumber;

            public MeasurementStatus Status => inner.Status;

            public bool Connect()
            {
                return inner.Connect();
            }

            public bool Disconnect()
            {
                return inner.Disconnect();
            }

            public bool GetOutputPower(out double power)
            {
                return inner.GetOutputPower(out power);
            }

            public bool GetWaveLength(out double wavelength)
            {
                return inner.GetWaveLength(out wavelength);
            }

            public bool Initialize(IMeasurementSetting setting)
            {
                return inner.Initialize(setting);
            }

            public bool SetOutputPower(double power)
            {
                return inner.SetOutputPower(power);
            }

            public bool SetWaveLength(double wavelength)
            {
                if (!inner.SetWaveLength(wavelength))
                    return false;

                var interval = defaultInterval;
                foreach (var item in waveLengthIntervals)
                {
                    if (Math.Abs(item.Key - wavelength) < 0.0001D)
                    {
                        interval = Math.Max(0, item.Value);
                        break;
                    }
                }

                if (interval > 0)
                    System.Threading.Thread.Sleep(interval);

                return true;
            }
        }

        public FormTestServer()
        {
            InitializeComponent();
            labelWaveLengthInterval = new Label()
            {
                AutoSize = true,
                Location = new Point(3, 63),
                Name = "labelWaveLengthInterval",
                Size = new Size(101, 12),
                TabIndex = 32,
                Text = "延时设置(ms)"
            };
            tbWLIntervalSetting = new TextBox()
            {
                Location = new Point(5, 79),
                Name = "tbWLIntervalSetting",
                Size = new Size(560, 21),
                TabIndex = 33
            };
            panel2.Controls.Add(tbWLIntervalSetting);
            panel2.Controls.Add(labelWaveLengthInterval);
#if TESTALL
            MeasurementManger.Regisry(
                "InstrumentService",
                "PointOpticalSource",
                typeof(DebuggerTLS),
                new List<Type>() { typeof(LANCommunicatior) },
                "TLSEmpty",
                "本机调试");

            MeasurementManger.Regisry(
                "InstrumentService",
                "Router",
                typeof(DebuggerRouter),
                new List<Type>() { typeof(LANCommunicatior) },
                "RouteEmpty",
                "本机调试");

            MeasurementManger.Regisry(
               "InstrumentService",
               "PolarizationController",
               typeof(DebuggerPointPDL),
               new List<Type>() { typeof(LANCommunicatior) },
               "RouteEmpty",
               "本机调试");


#endif

            MeasurementManger.Regisry(
               "InstrumentService",
               "PointOpticalSource",
               typeof(GeneralRouterOpticalSource),
               new List<Type>() { typeof(SerialPortCommunicatior) },
               "PointOpticalSource02",
               "点光源(1x3光开关)");


            MeasurementManger.Regisry(
               "InstrumentService",
               "PointOpticalSource",
               typeof(GeneralRouterOpticalSource),
               new List<Type>() { typeof(SerialPortCommunicatior) },
               "PointOpticalSource03",
               "点光源(1xN光开关)");

            MeasurementManger.Regisry(
              "InstrumentService",
              "PointOpticalSource",
               typeof(UCTunableLaserSource),
               new List<Type>() { typeof(SerialPortCommunicatior) },
               "GM8042C",
               "GM8042C");

            MeasurementManger.Regisry(
                "InstrumentService",
                "Router",
                typeof(FSW_1x2_SM),
                new List<Type>() { typeof(SerialPortCommunicatior) },
                "FSW_1x2_SM",
                "1x2光开关"); 
            

            MeasurementManger.Regisry(
                "InstrumentService",
                "Router",
                typeof(FSW_1xN_SM),
                new List<Type>() { typeof(SerialPortCommunicatior) },
                "FSW_1xN_SM",
                "1xN光开关");

            MeasurementManger.Regisry(
               "InstrumentService",
               "PolarizationController",
               typeof(UC8340PolarizationController),
               new List<Type>() { typeof(SerialPortCommunicatior) },
               "UC8340",
               "UC UC8340");

            MeasurementManger.Regisry(
               "InstrumentService",
               "PolarizationController",
               typeof(GM8015PolarizationController),
               new List<Type>() { typeof(SerialPortCommunicatior) },
               "GM8015",
               "UC GM8015");

            server = new ServerShareScheduler<PointTestServerController>();
            server.Controller.RegisterCallback(AddMessage, SetStatus);

            userControlInstrumentSettings = new[] { userControlInstrumentSetting1, userControlInstrumentSetting2, userControlInstrumentSetting3 };
            var types = new[] { "PointOpticalSource", "Router", "PolarizationController" };
            for (int i = 0; i < config.Length; i++)
            {
                config[i] = new InstrumentConfig("InstrumentService", types[i]);
                userControlInstrumentSettings[i].SetSetting("InstrumentService", types[i]);

                var data = new Dictionary<string, string>();
                data["Instrument_Type"] = config[i].Instrument_Type;
                data["Instrument_Communicator_Type"] = config[i].Instrument_Communicator_Type;
                data["Instrument_Communicator_Setting"] = config[i].Instrument_Communicator_Setting;
                userControlInstrumentSettings[i].SetData(data);

                if (types[i] == "PointOpticalSource")
                {
                    var waveLengths = GetConfiguredWaveLengths(config[i]);
                    tbWLSetting.Text = string.Join(",", waveLengths);
                    tbWLIntervalSetting.Text = FormatWaveLengthIntervals(
                        waveLengths,
                        GetConfiguredWaveLengthIntervals(config[i], waveLengths));
                }
            }

        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            label11.Text = server.ServerID;

            string name = Dns.GetHostName();
            IPAddress[] ipadrlist = Dns.GetHostAddresses(name);
            foreach (IPAddress ipa in ipadrlist)
            {
                if (ipa.AddressFamily == AddressFamily.InterNetwork)
                {
                    textBox6.Text += ipa.ToString();
                    textBox6.Text += "\r\n";
                }
            }
        }

        // <summary>
        /// 添加日志消息
        /// </summary>
        /// <param name="msg"></param>
        private void AddMessage(string msg)
        {
            if (this.IsDisposed)
                return;
            AppFramework.Context.Execute(
                  new Action(() =>
                  {
                      if (textBox1.Lines.Length > 500)
                          textBox1.Clear();
                      textBox1.AppendText($"{DateTime.Now:yyyy-MM-dd HH:mm:ss} {msg}\r\n");
                      textBox1.ScrollToCaret();
                  }));
        }

        /// <summary>
        /// 设置状态
        /// </summary>
        /// <param name="msg"></param>
        private void SetStatus(string msg)
        {
            if (this.IsDisposed)
                return;

            AppFramework.Context.Execute(
                   new Action(() =>
                   {
                       toolStripStatusLabel1.Text = msg;
                   }));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="e"></param>
        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);
            if (server != null)
            {
                server.Stop();
            }
        }
        private IOpticalSource laser;
        private IRouter router;
        private IPolarizationController pdl;

        private static List<double> ParseWaveLengths(string text)
        {
            return text
                .Split(new[] { ',', '，', ';', '；', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(q => q.Trim().CastTo(double.MinValue))
                .Where(q => q != double.MinValue)
                .ToList();
        }

        private static int GetWaveLengthInterval(IDictionary<double, int> settings, double wavelength)
        {
            if (settings != null)
            {
                foreach (var item in settings)
                {
                    if (Math.Abs(item.Key - wavelength) < 0.0001D)
                        return item.Value;
                }
            }

            return DefaultWaveLengthInterval;
        }

        private static List<double> GetConfiguredWaveLengths(InstrumentConfig instrumentConfig)
        {
            if (string.IsNullOrEmpty(instrumentConfig[WaveLengthSettingKey]))
                return new List<double>();

            return instrumentConfig[WaveLengthSettingKey]
                .FromJsonString<Dictionary<double, int[]>>()
                .Keys
                .ToList();
        }

        private static Dictionary<double, int> GetConfiguredWaveLengthIntervals(InstrumentConfig instrumentConfig, IList<double> waveLengths)
        {
            var settings = waveLengths.ToDictionary(q => q, q => DefaultWaveLengthInterval);
            var data = instrumentConfig[WaveLengthIntervalSettingKey];
            if (string.IsNullOrWhiteSpace(data))
                return settings;

            var customSettings = data.FromJsonString<Dictionary<double, int>>();
            if (customSettings == null)
                return settings;

            foreach (var item in customSettings)
            {
                settings[item.Key] = Math.Max(0, item.Value);
            }

            return settings;
        }

        private static string FormatWaveLengthIntervals(IEnumerable<double> waveLengths, IDictionary<double, int> settings)
        {
            return string.Join(",", waveLengths.Select(q => GetWaveLengthInterval(settings, q).ToString()));
        }

        private static bool TryParseWaveLengthIntervals(
            string text,
            IList<double> waveLengths,
            out Dictionary<double, int> settings,
            out string error)
        {
            settings = waveLengths.ToDictionary(q => q, q => DefaultWaveLengthInterval);
            error = "";
            if (string.IsNullOrWhiteSpace(text))
                return true;

            var parts = text
                .Split(new[] { ',', '，', ';', '；', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(q => q.Trim())
                .ToList();
            if (parts.Count != waveLengths.Count)
            {
                error = $"延时数量({parts.Count})与波长数量({waveLengths.Count})不一致";
                return false;
            }

            for (int i = 0; i < waveLengths.Count; i++)
            {
                var interval = parts[i].CastTo(int.MinValue);
                if (interval == int.MinValue || interval < 0)
                {
                    error = $"延时设置错误:{parts[i]}";
                    return false;
                }

                settings[waveLengths[i]] = interval;
            }

            return true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button1_Click(object sender, EventArgs e)
        {
            if (server.IsRunning)
            {
                if (!AppFramework.Context.ShowConfirm("服务已经启动，是否停止服务，停止后客户端将无法测试"))
                    return;

                server.Stop();
                button1.Text = "开始服务";
                AddMessage("服务已经停止");
                SetStatus("服务已经停止");
                for (int i = 0; i < userControlInstrumentSettings.Length; i++)
                {
                    userControlInstrumentSettings[i].Parent.Enabled = true;
                }

                return;
            }
            if (laser != null && laser.IsConnected)
                laser.Disconnect();
            if (router != null && router.IsConnected)
                router.Disconnect();
            if (pdl != null && pdl.IsConnected)
                pdl.Disconnect();

            Dictionary<double, int> waveLengthIntervals = null;
            for (int i = 0; i < userControlInstrumentSettings.Length; i++)
            {
                var data = userControlInstrumentSettings[i].GetData();
                foreach (var d in data)
                {
                    config[i][d.Key] = d.Value;
                }
                if (i == 0)
                {
                    var wls = ParseWaveLengths(tbWLSetting.Text);
                    if (wls.Count < 1)
                    {
                        AddMessage($"波长设置错误");
                        AppFramework.Context.ShowError("波长设置错误");
                        return;
                    }
                    string intervalError;
                    if (!TryParseWaveLengthIntervals(tbWLIntervalSetting.Text, wls, out waveLengthIntervals, out intervalError))
                    {
                        AddMessage(intervalError);
                        AppFramework.Context.ShowError(intervalError);
                        return;
                    }
                    var wlSetting = new Dictionary<double, int[]>();
                    for (int w = 0; w < wls.Count; w++)
                    {
                        wlSetting[wls[w]] = new int[] { 1, w + 1 };
                    }
                    config[i][WaveLengthSettingKey] = wlSetting.ToJsonString();
                    config[i][WaveLengthIntervalSettingKey] = waveLengthIntervals.ToJsonString();
                    tbWLIntervalSetting.Text = FormatWaveLengthIntervals(wls, waveLengthIntervals);
                }
            }

            var measurement = default(IMeasurement);

            if (!config[0].CreateMeasurementInstance(out measurement))
            {
                AddMessage($"光源初始错误");
                return;
            }
            laser = measurement as IOpticalSource;
            if (laser == null)
            {
                AddMessage($"光源初始错误");
                return;
            }
            if (!laser.Connect())
            {
                AddMessage($"连接光源失败:{laser.ErrorString}");
                laser = null;
                return;
            }

            if (!config[1].CreateMeasurementInstance(out measurement))
            {
                AddMessage($"光开关初始错误");
                return;
            }
            router = measurement as IRouter;
            if (router == null)
            {
                AddMessage($"光开关初始错误");
                return;
            }

            if (!router.Connect())
            {
                AddMessage($"光开关连接失败:{router.ErrorString}");
                router = null;
                return;
            }

            if (!config[2].CreateMeasurementInstance(out measurement))
            {
                AddMessage($"偏振控制器初始错误");
                return;
            }
            pdl = measurement as IPolarizationController;
            if (pdl == null)
            {
                AddMessage($"偏振控制器初始错误");
                return;
            }

            if (!pdl.Connect())
            {
                AddMessage($"偏振控制器连接失败:{router.ErrorString}");
                router = null;
                return;
            }

            laser = new WaveLengthDelayOpticalSource(
                laser,
                waveLengthIntervals ?? new Dictionary<double, int>(),
                DefaultWaveLengthInterval);
            server.Controller.Register(laser, router, pdl);
            if (!server.Start((int)numericUpDown1.Value))
            {
                AddMessage($"启动服务失败:{server.ErrorString}");
                SetStatus("启动服务失败");
                AppFramework.Context.ShowError($"启动服务失败:{server.ErrorString}");
                return;
            }
            AddMessage($"启动服务成功");
            SetStatus("启动服务成功");
            button1.Text = "停止服务";
            for (int i = 0; i < userControlInstrumentSettings.Length; i++)
            {
                userControlInstrumentSettings[i].Parent.Enabled = false;
            }
        }

    }
}
