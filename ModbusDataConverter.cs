using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModbusHelper
{
    /// <summary>
    /// 字节序枚举
    /// </summary>
    public enum ByteOrder
    {
        /// <summary>
        /// 大端序（网络字节序）
        /// </summary>
        BigEndian,
        /// <summary>
        /// 小端序
        /// </summary>
        LittleEndian
    }

    /// <summary>
    /// Modbus数据转换工具类
    /// </summary>
    public static class ModbusDataConverter
    {
        /// <summary>
        /// 将两个ushort合并为int32
        /// </summary>
        /// <param name="high">高16位</param>
        /// <param name="low">低16位</param>
        /// <returns>32位整数</returns>
        public static int ToInt32(ushort high, ushort low)
        {
            return (high << 16) | low;
        }

        /// <summary>
        /// 将两个ushort合并为uint32
        /// </summary>
        /// <param name="high">高16位</param>
        /// <param name="low">低16位</param>
        /// <returns>32位无符号整数</returns>
        public static uint ToUInt32(ushort high, ushort low)
        {
            return (uint)((high << 16) | low);
        }

        /// <summary>
        /// 将两个ushort合并为float（大端序）CDAB
        /// </summary>
        /// <param name="high">高16位</param>
        /// <param name="low">低16位</param>
        /// <returns>浮点数</returns>
        public static float ToFloat(ushort high, ushort low)
        {
            return ToFloat(high, low, ByteOrder.BigEndian);
        }

        /// <summary>
        /// 将两个ushort合并为float（指定字节序）
        /// </summary>
        /// <param name="high">高16位</param>
        /// <param name="low">低16位</param>
        /// <param name="byteOrder">字节序</param>
        /// <returns>浮点数</returns>
        public static float ToFloat(ushort high, ushort low, ByteOrder byteOrder)
        {
            byte[] bytes = new byte[4];

            if (byteOrder == ByteOrder.BigEndian)
            {
                // 大端序：高字节在前
                BitConverter.GetBytes(high).CopyTo(bytes, 0);
                BitConverter.GetBytes(low).CopyTo(bytes, 2);
            }
            else
            {
                // 小端序：低字节在前
                BitConverter.GetBytes(low).CopyTo(bytes, 0);
                BitConverter.GetBytes(high).CopyTo(bytes, 2);
            }

            return BitConverter.ToSingle(bytes, 0);
        }

        /// <summary>
        /// 将两个ushort合并为float（交换字节序）
        /// </summary>
        /// <param name="high">高16位</param>
        /// <param name="low">低16位</param>
        /// <returns>浮点数</returns>
        public static float ToFloatSwapped(ushort high, ushort low)
        {
            return ToFloat(low, high, ByteOrder.BigEndian);
        }

        /// <summary>
        /// 将ushort数组转换为float数组
        /// </summary>
        /// <param name="registers">寄存器数组</param>
        /// <returns>float数组</returns>
        public static float[] ToFloatArray(ushort[] registers)
        {
            if (registers.Length % 2 != 0)
                throw new ArgumentException("寄存器数量必须是偶数");

            float[] result = new float[registers.Length / 2];
            for (int i = 0; i < result.Length; i++)
            {
                result[i] = ToFloat(registers[i * 2], registers[i * 2 + 1]);
            }
            return result;
        }

        /// <summary>
        /// 将ushort数组转换为int数组
        /// </summary>
        /// <param name="registers">寄存器数组</param>
        /// <returns>int数组</returns>
        public static int[] ToInt32Array(ushort[] registers)
        {
            if (registers.Length % 2 != 0)
                throw new ArgumentException("寄存器数量必须是偶数");

            int[] result = new int[registers.Length / 2];
            for (int i = 0; i < result.Length; i++)
            {
                result[i] = ToInt32(registers[i * 2], registers[i * 2 + 1]);
            }
            return result;
        }

        /// <summary>
        /// 将ushort数组转换为字符串
        /// </summary>
        /// <param name="registers">寄存器数组</param>
        /// <param name="encoding">编码方式</param>
        /// <returns>字符串</returns>
        public static string RegistersToString(ushort[] registers, Encoding? encoding = null)
        {
            encoding ??= Encoding.ASCII;
            byte[] bytes = new byte[registers.Length * 2];

            for (int i = 0; i < registers.Length; i++)
            {
                BitConverter.GetBytes(registers[i]).CopyTo(bytes, i * 2);
            }

            return encoding.GetString(bytes).TrimEnd('\0');
        }

        /// <summary>
        /// 将int32转换为两个ushort
        /// </summary>
        /// <param name="value">32位整数</param>
        /// <returns>ushort数组[高16位, 低16位]</returns>
        public static ushort[] FromInt32(int value)
        {
            return new ushort[] { (ushort)(value >> 16), (ushort)(value & 0xFFFF) };
        }

        /// <summary>
        /// 将uint32转换为两个ushort
        /// </summary>
        /// <param name="value">32位无符号整数</param>
        /// <returns>ushort数组[高16位, 低16位]</returns>
        public static ushort[] FromUInt32(uint value)
        {
            return new ushort[] { (ushort)(value >> 16), (ushort)(value & 0xFFFF) };
        }

        /// <summary>
        /// 将float转换为两个ushort（默认字节序）
        /// </summary>
        /// <param name="value">浮点数</param>
        /// <returns>ushort数组[高16位, 低16位]</returns>
        public static ushort[] FromFloat(float value)
        {
            return FromFloat(value, ByteOrder.BigEndian);
        }

        /// <summary>
        /// 将float转换为两个ushort（指定字节序）
        /// </summary>
        /// <param name="value">浮点数</param>
        /// <param name="byteOrder">字节序</param>
        /// <returns>ushort数组[高16位, 低16位]</returns>
        public static ushort[] FromFloat(float value, ByteOrder byteOrder)
        {
            byte[] bytes = BitConverter.GetBytes(value);

            if (byteOrder == ByteOrder.BigEndian)
            {
                // 大端序：高字节在前
                return new ushort[]
                {
                    BitConverter.ToUInt16(bytes, 0),
                    BitConverter.ToUInt16(bytes, 2)
                };
            }
            else
            {
                // 小端序：低字节在前
                return new ushort[]
                {
                    BitConverter.ToUInt16(bytes, 2),
                    BitConverter.ToUInt16(bytes, 0)
                };
            }
        }

        /// <summary>
        /// 将float数组转换为ushort数组
        /// </summary>
        /// <param name="values">float数组</param>
        /// <returns>ushort数组</returns>
        public static ushort[] FromFloatArray(float[] values)
        {
            ushort[] result = new ushort[values.Length * 2];
            for (int i = 0; i < values.Length; i++)
            {
                ushort[] temp = FromFloat(values[i]);
                result[i * 2] = temp[0];
                result[i * 2 + 1] = temp[1];
            }
            return result;
        }

        /// <summary>
        /// 将int数组转换为ushort数组
        /// </summary>
        /// <param name="values">int数组</param>
        /// <returns>ushort数组</returns>
        public static ushort[] FromInt32Array(int[] values)
        {
            ushort[] result = new ushort[values.Length * 2];
            for (int i = 0; i < values.Length; i++)
            {
                ushort[] temp = FromInt32(values[i]);
                result[i * 2] = temp[0];
                result[i * 2 + 1] = temp[1];
            }
            return result;
        }

        /// <summary>
        /// 将字符串转换为ushort数组
        /// </summary>
        /// <param name="value">字符串</param>
        /// <param name="encoding">编码方式</param>
        /// <returns>ushort数组</returns>
        public static ushort[] FromString(string value, Encoding? encoding = null)
        {
            encoding ??= Encoding.ASCII;
            byte[] bytes = encoding.GetBytes(value);

            // 确保字节数是偶数
            if (bytes.Length % 2 != 0)
            {
                Array.Resize(ref bytes, bytes.Length + 1);
            }

            ushort[] result = new ushort[bytes.Length / 2];
            for (int i = 0; i < result.Length; i++)
            {
                result[i] = BitConverter.ToUInt16(bytes, i * 2);
            }
            return result;
        }

        /// <summary>
        /// 将bool数组转换为byte数组
        /// </summary>
        /// <param name="values">bool数组</param>
        /// <returns>byte数组</returns>
        public static byte[] FromBoolArray(bool[] values)
        {
            int byteCount = (values.Length + 7) / 8;
            byte[] result = new byte[byteCount];

            for (int i = 0; i < values.Length; i++)
            {
                if (values[i])
                {
                    result[i / 8] |= (byte)(1 << (i % 8));
                }
            }

            return result;
        }

        /// <summary>
        /// 将byte数组转换为bool数组
        /// </summary>
        /// <param name="bytes">byte数组</param>
        /// <param name="bitCount">位数</param>
        /// <returns>bool数组</returns>
        public static bool[] ToBoolArray(byte[] bytes, int bitCount)
        {
            bool[] result = new bool[bitCount];

            for (int i = 0; i < bitCount; i++)
            {
                int byteIndex = i / 8;
                int bitIndex = i % 8;
                result[i] = (bytes[byteIndex] & (1 << bitIndex)) != 0;
            }

            return result;
        }
    }
}
