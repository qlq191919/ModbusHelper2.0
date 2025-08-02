using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModbusHelper
{
    /// <summary>
    /// Modbus设备基类
    /// </summary>
    public abstract class ModbusDevice : IModbusConn
    {
        #region IModbusConnectionConfig 实现
        public abstract ModbusConnType Type
        {
            get;
        }
        public int TimeoutMs { get; set; } = 3000;
        public int RetryCount { get; set; } = 3;
        #endregion



        /// <summary>
        /// 设备名称
        /// </summary>
        public string Name { get; set; } = "ModbusDevice";

        /// <summary>
        /// 设备描述
        /// </summary>
        public string Description { get; set; } = "";

        protected ModbusDevice()
        {
        }


    }

    /// <summary>
    /// TCP设备类
    /// </summary>
    public class TcpModbusDevice : ModbusDevice
    {
        public override ModbusConnType Type => ModbusConnType.TCP;
        public string IpAddress { get; set; } = "127.0.0.1";
        public int Port { get; set; } = 502;

        public TcpModbusDevice() { }

        public TcpModbusDevice(string ipAddress, int port)

        {
            IpAddress = ipAddress;
            Port = port;
        }

        public TcpModbusDevice(string ipAddress, int port, string name, string description = "")
        {
            IpAddress = ipAddress;
            Port = port;
            Name = name;
            Description = description;
        }
    }

    /// <summary>
    /// RTU设备类
    /// </summary>
    public class RtuModbusDevice : ModbusDevice
    {
        public override ModbusConnType Type => ModbusConnType.RTU;
        public string ComPort { get; set; } = "COM1";
        public int BaudRate { get; set; } = 9600;
        public Parity Parity { get; set; } = Parity.None;
        public int DataBits { get; set; } = 8;
        public StopBits StopBits { get; set; } = StopBits.One;

        public RtuModbusDevice()
        {
        }

        public RtuModbusDevice(string comPort, int baudRate, Parity parity, int dataBits, StopBits stopBits = 0)
        {
            ComPort = comPort;
            BaudRate = baudRate;
            Parity = parity;
            DataBits = dataBits;
            StopBits = stopBits;
        }

        public RtuModbusDevice(string comPort, int baudRate, Parity parity, int dataBits, StopBits stopBits = 0, string name = "", string description = "")

        {
            ComPort = comPort;
            BaudRate = baudRate;
            Parity = parity;
            DataBits = dataBits;
            StopBits = stopBits;
            Name = name;
            Description = description;
        }
    }
    public static class ModbusDeviceFactory
    {
        /// <summary>
        /// 创建TCP设备
        /// </summary>
        /// <param name="ipAddress">IP地址</param>
        /// <param name="port">端口</param>
        /// <param name="slaveAddress">从站地址</param>
        /// <param name="name">设备名称</param>
        /// <param name="description">设备描述</param>
        /// <returns>TCP设备对象</returns>
        public static TcpModbusDevice CreateTcpDevice(string ipAddress, int port, string name = "", string description = "")
        {
            return new TcpModbusDevice(ipAddress, port, name, description);
        }

        /// <summary>
        /// 创建RTU设备
        /// </summary>
        /// <param name="comPort">串口名称</param>
        /// <param name="baudRate">波特率</param>
        /// <param name="slaveAddress">从站地址</param>
        /// <param name="name">设备名称</param>
        /// <param name="description">设备描述</param>
        /// <returns>RTU设备对象</returns>
        public static RtuModbusDevice CreateRtuDevice(string comPort, int baudRate, Parity parity, int dataBits, StopBits stopBits = 0, string name = "", string description = "")
        {
            return new RtuModbusDevice(comPort, baudRate, parity, dataBits, stopBits = 0, name = "", description = "");
        }

        public class DataDevice : IDevice
        {
            public byte SlaveAddress { get; set; }
            

            public ushort StartAddress { get; set; }

            public ushort DataLength { get; set; }

            public string Name { get; set; }="DataDevice";
            public string Description { get; set; } = "";

        }
public static DataDevice CreateDataDevice(byte slaveAddress, ushort startAddress, ushort dataLength, string name = "", string description = "")
        {
            return new DataDevice() { SlaveAddress = slaveAddress, StartAddress = startAddress, DataLength = dataLength, Name = name, Description = description };
        }
    }
}
