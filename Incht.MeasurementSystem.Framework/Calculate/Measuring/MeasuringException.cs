using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Incht.MeasurementSystem.Framework.Calculate.Measuring
{
    public class MeasuringException : Exception
    {
        public MeasuringException(string message) : base(message) { }
    }
}
