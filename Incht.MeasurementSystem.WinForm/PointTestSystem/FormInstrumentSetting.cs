using Incht.BusinessLogic.Controller;
using Incht.BusinessLogic.ViewModel;
using Incht.Common.Extensions;
using Incht.Windows;
using Incht.Windows.Mvvm;
using Incht.WinForm.MeasurementSystem;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Incht.WinForm.PointTestSystem
{
    public partial class FormInstrumentSetting : Form
    {
        private readonly Dictionary<MeasurementController.InstrumentType, UserControlInstrumentSetting> userControlInstrumentSettings;

        public FormInstrumentSetting()
        {
            InitializeComponent();

            userControlInstrumentSettings = new Dictionary<MeasurementController.InstrumentType, UserControlInstrumentSetting>();
            
            userControlInstrumentSettings[MeasurementController.InstrumentType.PowerMeter] = userControlInstrumentSetting2;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            foreach (var item in userControlInstrumentSettings)
            {
                item.Value.SetSetting(Framework.Program.AppID, item.Key.ToString());

                var data = new Dictionary<string, string>();
                data["Instrument_Type"] = MeasurementController.Configs[item.Key].Instrument_Type;
                data["Instrument_Communicator_Type"] = MeasurementController.Configs[item.Key].Instrument_Communicator_Type;
                data["Instrument_Communicator_Setting"] = MeasurementController.Configs[item.Key].Instrument_Communicator_Setting;
                item.Value.SetData(data);
            }
            if (!string.IsNullOrEmpty(MeasurementController.ServerConfig.Instrument_Communicator_Setting))
                userControlLANSetting1.SetData(MeasurementController.ServerConfig.Instrument_Communicator_Setting);


            if (!string.IsNullOrEmpty(MeasurementController.ServerConfig["Instrument_ClientID"]))
                numericUpDown1.Value = MeasurementController.ServerConfig["Instrument_ClientID"].CastTo<int>();
            if (!string.IsNullOrEmpty(MeasurementController.ServerConfig["Instrument_PDLRate"]))
                numericUpDown3.Value = MeasurementController.ServerConfig["Instrument_PDLRate"].CastTo<int>();
            if (!string.IsNullOrEmpty(MeasurementController.ServerConfig["Instrument_PDLTestTime"]))
                numericUpDown2.Value = MeasurementController.ServerConfig["Instrument_PDLTestTime"].CastTo<int>();
        }

        private void btSave_Click(object sender, EventArgs e)
        {
            foreach (var item in userControlInstrumentSettings)
            {
                var data = item.Value.GetData();
                foreach (var d in data)
                {
                    MeasurementController.Configs[item.Key][d.Key] = d.Value;
                }
            }

            MeasurementController.ServerConfig.Instrument_Communicator_Type = "LANCommunicatior";
            MeasurementController.ServerConfig.Instrument_Communicator_Setting = userControlLANSetting1.GetData();

            MeasurementController.ServerConfig["Instrument_ClientID"] = numericUpDown1.Value.ToString();
            MeasurementController.ServerConfig["Instrument_PDLTestTime"] = numericUpDown2.Value.ToString();
            MeasurementController.ServerConfig["Instrument_PDLRate"] = numericUpDown3.Value.ToString();

            AppFramework.Context.ShowAlert("保存成功设置");
            this.Close();
        }

    }
}
