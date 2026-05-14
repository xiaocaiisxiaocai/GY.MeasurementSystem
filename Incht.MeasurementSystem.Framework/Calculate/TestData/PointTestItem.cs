using Incht.BusinessLogic.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;

namespace Incht.MeasurementSystem.Framework.Calculate.TestData
{
    public class PointTestItem
    {
        private TPointTestItem data;

        public PointTestItem(TPointTestItem d)
        {
            data = d;
        }

        public PointTestItem(
            double wl, 
            double mp, 
            double p,
            double il,
            double pdl,
            double max,
            double min,
            double avg,
            params double[] ex)
        {
            data = new TPointTestItem()
            {
                WaveLength = wl,
                MonitorPower = mp,
                Power = p,
                IL = il,
                PDL = pdl,
                MaxPower = max,
                MinPower = min,
                AvgPower = avg,
                ExtendData = ex == null ? new double[0] : ex
            };
        }



        [Display(Name = "波长")]
        public double WaveLength
        {
            get
            {
                return data.WaveLength;
            }
        }

        [Display(Name = "监控功率")]
        public double MonitorPower
        {
            get
            {
                return data.MonitorPower;
            }
        }

        [Display(Name = "功率")]
        public double Power
        {
            get
            {
                return data.Power;
            }
        }

        [Display(Name = "插损")]
        public double IL
        {
            get
            {
                return data.IL;
            }
        }

        [Display(Name = "PDL")]
        public double PDL
        {
            get
            {
                return data.PDL;
            }
        }


        [Display(Name = "最大功率")]
        public double MaxPower
        {
            get
            {
                return data.MaxPower;
            }
        }

        [Display(Name = "最小功率")]
        public double MinPower
        {
            get
            {
                return data.MinPower;
            }
        }

        [Display(Name = "平均功率")]
        public double AvgPower
        {
            get
            {
                return data.AvgPower;
            }
        }


        [Display(Name = "扩展数据")]
        public double[] ExtendData
        {
            get
            {
                return data.ExtendData;
            }
        }
    }
}
