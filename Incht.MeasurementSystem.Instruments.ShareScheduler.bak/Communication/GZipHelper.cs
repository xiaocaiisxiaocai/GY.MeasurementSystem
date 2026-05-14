using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ICSharpCode.SharpZipLib.GZip;
using System.IO;

namespace Incht.MeasurementSystem.Instruments.ShareScheduler.Communication
{
    static class GZipHelper
    {
        /// <summary>
        /// 压缩
        /// </summary>
        /// <param name="rawData"></param>
        /// <returns></returns>
        public static byte[] Compress(byte[] rawData)
        {
            MemoryStream ms = new MemoryStream();
            GZipOutputStream compressedzipStream = new GZipOutputStream(ms);
            compressedzipStream.Write(rawData, 0, rawData.Length);
            compressedzipStream.Close();
            return ms.ToArray();
        }

        /// <summary>
        /// 解压
        /// </summary>
        /// <param name="byteArray"></param>
        /// <returns></returns>
        public static byte[] Decompress(byte[] byteArray)
        {
            GZipInputStream gzi = new GZipInputStream(new MemoryStream(byteArray));

            MemoryStream re = new MemoryStream(byteArray.Length);
            int count;
            byte[] data = new byte[byteArray.Length];
            while ((count = gzi.Read(data, 0, data.Length)) != 0)
            {
                re.Write(data, 0, count);
            }
            byte[] overarr = re.ToArray();
            return overarr;
        }
    }
}
