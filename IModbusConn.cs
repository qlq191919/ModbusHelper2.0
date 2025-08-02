using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModbusHelper
{
    public interface IModbusConn
    {
        ModbusConnType Type
        {
            get;
        }
        int TimeoutMs
        {
            get; set;
        }
        int RetryCount
        {
            get; set;
        }
    }
    public interface ITcpConn : IModbusConn
    {
        string IpAddress
        {
            get; set;
        }
        int Port
        {
            get; set;
        }
    }

    public interface IRtuConn : IModbusConn
    {
        string ComPort
        {
            get; set;
        }
        int BaudRate
        {
            get; set;
        }
        Parity Parity
        {
            get; set;
        }
        int DataBits
        {
            get; set;
        }
        StopBits StopBits
        {
            get; set;
        }
    }
    public enum ModbusConnType
    {
        /// <summary>
        /// 未连接
        /// </summary>
        None,

        /// <summary>
        /// TCP连接
        /// </summary>
        TCP,

        /// <summary>
        /// RTU连接
        /// </summary>
        RTU
    }
}

