using Incht.Common.Extensions;
using Incht.Common.Utility;
using Incht.MeasurementSystem.Instruments;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Incht.MeasurementSystem.InstrumentService.Instruments
{
    public class PCM001PolarizationController : BaseMeasurement, IPolarizationController
    {
        private int timeout = 5000;
        private string name = "";
        private string sn = "";

        public override string MeasurementName
        {
            get
            {
                if (string.IsNullOrEmpty(name) && !GetIDN())
                    return "";

                return string.IsNullOrEmpty(name) ? "" : name;
            }
        }

        public override string MeasurementSerialNumber
        {
            get
            {
                if (string.IsNullOrEmpty(sn) && !GetIDN())
                    return "";

                return string.IsNullOrEmpty(sn) ? "" : sn;
            }
        }

        private bool GetIDN()
        {
            if (!SendCommand("*IDN?", _receiveData, (sb) => { return sb.Length > 24; }))
                return false;

            var idn = _receiveData.ToString().Split(',').Select(q => q.Trim()).ToArray();

            if (idn.Length < 3)
            {
                ErrorString = "仪器类型错误";
                return false;
            }

            name = idn[1];
            sn = idn[2];
            return true;
        }


        public override bool Connect()
        {
            if (!base.Connect())
            {
                return false;
            }
            if (!GetIDN())
            {
                Disconnect();
                ErrorString = "仪器类型错误";

                return false;
            }
            ;
            curPos[0] = -1D;
            curPos[1] = -1D;
            curPos[2] = -1D;
            pdlStatus = false;
            return true;
        }

        public bool Reset()
        {
            if (!SendCommand("SOUR:PDL:RESET", _receiveData, (sb) => { return sb.Contains("RESET"); }))
                return false;

            pdlStatus = false;
            curPos[0] = 0D;
            curPos[1] = 0D;
            curPos[2] = 0D;
            return true;
        }

        public bool SetAuto(bool status)
        {
            if (status)
            {
                if (!SendCommand("SOUR:PDL:START", _receiveData, (sb) => { return sb.Contains("START"); }))
                    return false;

                pdlStatus = true;
            }
            else
            {
                if (!SendCommand("SOUR:PDL:STOP", _receiveData, (sb) => { return sb.Contains("STOP"); }))
                    return false;
                pdlStatus = false;
            }
            curPos[0] = -1D;
            curPos[1] = -1D;
            curPos[2] = -1D;
            return true;
        }

        public bool GetAuto(out bool status)
        {
            status = pdlStatus;
            return true;
        }

        private double _rate = 0;
        public bool SetRate(double rate)
        {
            _rate = (int)rate;
            if (!SendCommand($":CONTrol:SCRambler:RATE {_rate}", _receiveData, (sb) => { return sb.Contains("RATE"); }))
                return false;
            return true;
        }

        private bool pdlStatus = false;

        public bool GetRate(out double rate)
        {
            rate = _rate;

            return true;
        }

        private static string[] paddleStr = new string[] { "A", "B", "C" };
        private double[] curPos = new double[] { -1D, -1D, -1D };
        public bool SetPosition(int paddle, double pos)
        {
            if (paddle < 1 || paddle > curPos.Length || pos < -240 || pos > 240)
            {
                ErrorString = "参数错误";
                return false;
            }

            var index = paddle - 1;
            var cpos = curPos[index];
            var str = paddleStr[index];
            if (cpos < 0 || (pos == 0 && cpos != pos))
            {
                if (!SendCommand($"SOUR:PDL:RESET:{str}", _receiveData, (sb) => { return sb.Contains("RESET"); }))
                    return false;

                cpos = 0;
            }

            var dpos = (int)(pos - cpos);

            //Common.Log.LogHelper.WriteDebugLog($"目标{pos}, 当前{cpos}, 转角{dpos}");
            if (dpos == 0)
            {
                curPos[index] = Math.Abs(pos);
                return true;
            }

            if (dpos < 0)
            {
                str = $"R{str}";
            }

            var rpos = Math.Abs(dpos);
            if (!SendCommand($"SOUR:RUN:{str} {rpos}", _receiveData, (sb) => { return sb.Contains("Done") || sb.Contains("STOP"); }))
                return false;

            if (_receiveData.Contains("STOP"))
            {
                if (dpos > 0)
                    pos = 240D;
                else
                    pos = 0D;

            }
            curPos[index] = Math.Abs(pos);
            return true;
        }

        public bool GetPosition(int paddle, out double pos)
        {
            pos = 0;
            if (paddle < 1 || paddle > curPos.Length)
                return false;

            pos = curPos[paddle - 1];
            if (pos < 0)
            {
                pos = 0;
            }

            return true;
        }

        private readonly ExecuteTimeSpan span = new ExecuteTimeSpan();

        protected bool SendCommand(string command, StringBuilder data = null, Func<StringBuilder, bool> check = null)
        {
            return span.Execute(() =>
            {
                return SendCommandBase(command, data, check);
            }, 50);
        }

        private bool SendCommandBase(string command, StringBuilder data, Func<StringBuilder, bool> check)
        {
            //Common.Log.LogHelper.WriteDebugLog(command);

            if (!SendCommand(
                command,
                "",
                data,
                timeout,
                check))
            {
                return false;
            }
            //Common.Log.LogHelper.WriteDebugLog(data.ToString());
            return true;
        }

    }
}
