using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ICSharpCode.SharpZipLib.GZip;
using System.IO;

namespace Incht.MeasurementSystem.Instruments.ShareScheduler.Communication.Message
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
            var data = default(byte[]);
            using (MemoryStream ms = new MemoryStream())
            {
                using (GZipOutputStream compressedzipStream = new GZipOutputStream(ms))
                {
                    compressedzipStream.Write(rawData, 0, rawData.Length);
                }
                data = ms.ToArray();
            }
            return data;
        }

        /// <summary>
        /// 解压
        /// </summary>
        /// <param name="byteArray"></param>
        /// <returns></returns>
        public static byte[] Decompress(byte[] byteArray)
        {
            using (GZipInputStream gzi = new GZipInputStream(new MemoryStream(byteArray)))
            {
                byte[] overarr;
                using (MemoryStream re = new MemoryStream())
                {
                    int count;
                    byte[] data = new byte[byteArray.Length];
                    while ((count = gzi.Read(data, 0, data.Length)) != 0)
                    {
                        re.Write(data, 0, count);
                    }
                    overarr = re.ToArray();
                }

                return overarr;
            }
        }
    }
}
