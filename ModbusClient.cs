using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using Modbus.Device;
using System.Threading.Tasks;
using static ModbusHelper.ModbusDeviceFactory;

namespace ModbusHelper
{
    public class ModbusClient : IDisposable
    {
        
        private bool _disposed = false;
        private TcpClient? _tcpClient;
        private SerialPort? _serialPort;
        private IModbusMaster? _master;
        public bool IsConnected => _master != null;

        /// <summary>
        /// 连接类型
        /// </summary>
        public ModbusConnType ConnectionType { get; private set; }
        /// <summary>
        /// 构造函数
        /// </summary>
        public ModbusClient() { }
        #region 创建连接

        /// <summary>
        /// 连接到设备
        /// </summary>
        /// <param name="device">设备对象</param>
        /// <returns>连接是否成功</returns>
        public async Task<bool> ConnectAsync(ModbusDevice device)
        {
            switch (device.Type)
            {
                case ModbusConnType.TCP:
                    if (device is TcpModbusDevice tcpDevice)
                    {
                        try
                        {
                            if (IsConnected)
                                Disconnect();

                            _tcpClient = new TcpClient();
                            await _tcpClient.ConnectAsync(tcpDevice.IpAddress, tcpDevice.Port);

                            _master = ModbusIpMaster.CreateIp(_tcpClient);

                            return true;
                        }
                        catch (Exception ex)
                        {
                            throw new ModbusException($"TCP连接失败: {ex.Message}", ex);
                        }
                    }
                    break;
                case ModbusConnType.RTU:
                    if (device is RtuModbusDevice rtuDevice)
                    {
                        try
                        {
                            if (IsConnected)
                                Disconnect();

                            _serialPort = new SerialPort(rtuDevice.ComPort, rtuDevice.BaudRate, rtuDevice.Parity, rtuDevice.DataBits, rtuDevice.StopBits);
                            _serialPort.Open();

                            _master = ModbusSerialMaster.CreateRtu(_serialPort);
                            return true;
                        }
                        catch (Exception ex)
                        {
                            throw new ModbusException($"RTU连接失败: {ex.Message}", ex);
                        }
                    }
                    break;
            }
            throw new ModbusException($"不支持的连接类型: {device.Type}");
        }
        public void Disconnect()
        {
            try
            {
                _master?.Dispose();
                _master = null;

                _tcpClient?.Close();
                _tcpClient?.Dispose();
                _tcpClient = null;

                _serialPort?.Close();
                _serialPort?.Dispose();
                _serialPort = null;

                ConnectionType = ModbusConnType.None;
            }
            catch (Exception ex)
            {
                throw new ModbusException($"断开连接失败: {ex.Message}", ex);
            }
        }
        #endregion
        #region 读写数据
        /// <summary>
        /// 异步读取保持寄存器
        /// </summary>
        public async Task<ushort[]> ReadHoldingRegistersAsync(DataDevice device)
        {

            return await Task.Run(() =>
            {
                EnsureConnected();
                return _master!.ReadHoldingRegisters(device.SlaveAddress, device.StartAddress, device.DataLength);
            });
        }
        public ushort[] ReadHoldingRegisters(DataDevice device)
        {
            EnsureConnected();
            return _master!.ReadHoldingRegisters(device.SlaveAddress, device.StartAddress, device.DataLength);
        }

        /// <summary>
        /// 异步读取输入寄存器
        /// </summary>
        public async Task<ushort[]> ReadInputRegistersAsync(DataDevice device)
        {

            return await Task.Run(() =>
            {
                EnsureConnected();
                return _master!.ReadInputRegisters(device.SlaveAddress, device.StartAddress, device.DataLength);
            });
        }
        public ushort[] ReadInputRegisters(DataDevice device)
        {
            EnsureConnected();
            return _master!.ReadInputRegisters(device.SlaveAddress, device.StartAddress, device.DataLength);
        }

        /// <summary>
        /// 异步读取线圈
        /// </summary>
        public async Task<bool[]> ReadCoilsAsync(DataDevice device)
        {

            return await Task.Run(() =>
            {
                EnsureConnected();
                return _master!.ReadCoils(device.SlaveAddress, device.StartAddress, device.DataLength);
            });
        }
        public bool[] ReadCoils(DataDevice device)
        {
            EnsureConnected();
            return _master!.ReadCoils(device.SlaveAddress, device.StartAddress, device.DataLength);
        }
        /// <summary>
        /// 异步读取离散输入
        /// </summary>
        public async Task<bool[]> ReadInputsAsync(DataDevice device)
        {

            return await Task.Run(() =>
            {
                EnsureConnected();
                return _master!.ReadInputs(device.SlaveAddress, device.StartAddress, device.DataLength);
            });
        }
        public bool[] ReadInputs(DataDevice device)
        {
            EnsureConnected();
            return _master!.ReadInputs(device.SlaveAddress, device.StartAddress, device.DataLength);
        }

        /// <summary>
        /// 异步写入单个寄存器
        /// </summary>
        public async Task WriteSingleRegisterAsync(DataDevice device, ushort value)
        {

            await Task.Run(() =>
            {
                EnsureConnected();
                _master!.WriteSingleRegister(device.SlaveAddress, device.StartAddress, value);
            });
        }
        public void WriteSingleRegister(DataDevice device, ushort value)
        {
            EnsureConnected();
            _master!.WriteSingleRegister(device.SlaveAddress, device.StartAddress, value);
        }

        /// <summary>
        /// 异步写入多个寄存器
        /// </summary>
        public async Task WriteMultipleRegistersAsync(DataDevice device, ushort[] values)
        {

            await Task.Run(() =>
            {
                EnsureConnected();
                _master!.WriteMultipleRegisters(device.SlaveAddress, device.StartAddress, values);
            });
        }
        public void WriteMultipleRegisters(DataDevice device, ushort[] values)
        {
            EnsureConnected();
            _master!.WriteMultipleRegisters(device.SlaveAddress, device.StartAddress, values);
        }

        /// <summary>
        /// 异步写入单个线圈
        /// </summary>
        public async Task WriteSingleCoilAsync(DataDevice device, bool value)
        {

            await Task.Run(() =>
            {
                EnsureConnected();
                _master!.WriteSingleCoil(device.SlaveAddress, device.StartAddress, value);
            });
        }
        public void WriteSingleCoil(DataDevice device, bool value)
        {
            EnsureConnected();
            _master!.WriteSingleCoil(device.SlaveAddress, device.StartAddress, value);
        }

        /// <summary>
        /// 异步写入多个线圈
        /// </summary>
        public async Task WriteMultipleCoilsAsync(DataDevice device, bool[] values)
        {

            await Task.Run(() =>
            {
                EnsureConnected();
                _master!.WriteMultipleCoils(device.SlaveAddress, device.StartAddress, values);
            });
        }
        public void WriteMultipleCoils(DataDevice device, bool[] values)
        {
            EnsureConnected();
            _master!.WriteMultipleCoils(device.SlaveAddress, device.StartAddress, values);
        }
        #endregion
        #region 高级数据类型操作

        /// <summary>
        /// 读取32位整数
        /// </summary>
        public async Task<int> ReadInt32Async(DataDevice device)
        {
            var registers = await ReadHoldingRegistersAsync(device);
            return ModbusDataConverter.ToInt32(registers[0], registers[1]);
        }

        /// <summary>
        /// 读取无符号32位整数
        /// </summary>
        public async Task<uint> ReadUInt32Async(DataDevice device)
        {
            var registers = await ReadHoldingRegistersAsync(device);
            return ModbusDataConverter.ToUInt32(registers[0], registers[1]);
        }

        /// <summary>
        /// 读取浮点数CDAB
        /// </summary>
        public async Task<float> ReadFloatAsync(DataDevice device)
        {
            var registers = await ReadHoldingRegistersAsync(device);
            return ModbusDataConverter.ToFloat(registers[0], registers[1]);
        }

        /// <summary>
        /// 读取浮点数（指定字节序）CDAB(大端），ABCD(小端)
        /// </summary>
        public async Task<float> ReadFloatAsync(DataDevice device, ByteOrder byteOrder)
        {
            var registers = await ReadHoldingRegistersAsync(device);
            return ModbusDataConverter.ToFloat(registers[0], registers[1], byteOrder);
        }

        /// <summary>
        /// 读取浮点数（交换字节序）ABCD
        /// </summary>
        public async Task<float> ReadFloatSwappedAsync(DataDevice device)
        {
            var registers = await ReadHoldingRegistersAsync(device);
            return ModbusDataConverter.ToFloatSwapped(registers[0], registers[1]);
        }

        /// <summary>
        /// 读取字符串
        /// </summary>
        public async Task<string> ReadStringAsync(DataDevice device)
        {
            var registers = await ReadHoldingRegistersAsync(device);
            return ModbusDataConverter.RegistersToString(registers);
        }

        /// <summary>
        /// 写入32位整数
        /// </summary>
        public async Task WriteInt32Async(DataDevice device, int value)
        {
            var registers = ModbusDataConverter.FromInt32(value);
            device.DataLength = (ushort)registers.Length;
            await WriteMultipleRegistersAsync(device, registers);
        }

        /// <summary>
        /// 写入无符号32位整数
        /// </summary>
        public async Task WriteUInt32Async(DataDevice device, uint value)
        {
            var registers = ModbusDataConverter.FromUInt32(value);
            device.DataLength = (ushort)registers.Length;
            await WriteMultipleRegistersAsync(device, registers);
        }

        /// <summary>
        /// 写入浮点数CDAB
        /// </summary>
        public async Task WriteFloatAsync(DataDevice device, float value)
        {
            var registers = ModbusDataConverter.FromFloat(value);
            device.DataLength = (ushort)registers.Length;
            await WriteMultipleRegistersAsync(device, registers);
        }

        /// <summary>
        /// 写入字符串
        /// </summary>
        public async Task WriteStringAsync(DataDevice device, string value)
        {
            var registers = ModbusDataConverter.FromString(value);
            device.DataLength = (ushort)registers.Length;
            await WriteMultipleRegistersAsync(device, registers);
        }

        #endregion
        #region 私有方法

        /// <summary>
        /// 确保已连接
        /// </summary>
        private void EnsureConnected()
        {
            if (!IsConnected)
            {
                throw new ModbusException("未连接到Modbus设备");
            }
        }

        #endregion

        #region IDisposable

        /// <summary>
        /// 释放资源
        /// </summary>
        public void Dispose()
        {
            if (!_disposed)
            {
                Disconnect();
                _disposed = true;
            }
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposing && !_disposed)
            {
                Disconnect();
                _disposed = true;
            }
        }

        #endregion
    }
}
