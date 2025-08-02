# ModbusHelper DLL 使用说明文档

## 概述

ModbusHelper 是一个基于 .NET 8.0 的 Modbus 通信库，支持 TCP 和 RTU 两种连接方式。该库提供了简单易用的 API 接口，支持 Modbus 协议的各种读写操作，包括寄存器、线圈、离散输入等数据类型的读写。

## 系统要求

- .NET 8.0 或更高版本
- 支持 Windows、Linux、macOS 等平台

## 依赖包

- NModbus4.NetCore (3.0.0)
- System.IO.Ports (9.0.7)

## 基本使用流程

### 1. 创建连接设备

使用 `ModbusDeviceFactory` 工厂类创建连接设备：

```csharp
// 创建 TCP 设备
var tcpDevice = ModbusDeviceFactory.CreateTcpDevice("192.168.1.100", 502, "PLC设备", "西门子PLC");

// 创建 RTU 设备
var rtuDevice = ModbusDeviceFactory.CreateRtuDevice("COM1", 9600, Parity.None, 8, StopBits.One, "串口设备", "串口PLC");
```

### 2. 创建 ModbusClient 实例

```csharp
using var client = new ModbusClient();
```

### 3. 连接到设备

```csharp
bool connected = await client.ConnectAsync(tcpDevice);
if (connected)
{
    Console.WriteLine("连接成功！");
}
```

### 4. 创建数据设备

```csharp
// 创建数据设备：从站地址1，起始地址100，读取1个寄存器，设备名称"1号"，描述"123"
var dataDevice = ModbusDeviceFactory.CreateDataDevice(1, 100, 1, "1号", "123");
```

### 5. 读写设备数据

```csharp
// 读取保持寄存器
ushort[] registers = await client.ReadHoldingRegistersAsync(dataDevice);

// 写入单个寄存器
await client.WriteSingleRegisterAsync(dataDevice, 12345);

// 读取线圈
bool[] coils = await client.ReadCoilsAsync(dataDevice);

// 写入单个线圈
await client.WriteSingleCoilAsync(dataDevice, true);
```

### 6. 断开连接

```csharp
client.Disconnect();
// 或者使用 using 语句自动释放资源
```

## 详细 API 说明

### ModbusDeviceFactory 工厂类

#### 创建连接设备

```csharp
// TCP 设备
public static TcpModbusDevice CreateTcpDevice(string ipAddress, int port, string name = "", string description = "")

// RTU 设备
public static RtuModbusDevice CreateRtuDevice(string comPort, int baudRate, Parity parity, int dataBits, StopBits stopBits = 0, string name = "", string description = "")

// 数据设备
public static DataDevice CreateDataDevice(byte slaveAddress, ushort startAddress, ushort dataLength, string name = "", string description = "")
```

#### 参数说明

**TCP 设备参数：**
- `ipAddress`: 设备IP地址
- `port`: 端口号（默认502）
- `name`: 设备名称
- `description`: 设备描述

**RTU 设备参数：**
- `comPort`: 串口名称（如"COM1"）
- `baudRate`: 波特率
- `parity`: 校验位
- `dataBits`: 数据位
- `stopBits`: 停止位
- `name`: 设备名称
- `description`: 设备描述

**数据设备参数：**
- `slaveAddress`: Modbus从站地址
- `startAddress`: 起始地址
- `dataLength`: 数据长度
- `name`: 设备名称
- `description`: 设备描述

### ModbusClient 类

#### 连接管理

```csharp
// 异步连接
public async Task<bool> ConnectAsync(ModbusDevice device)

// 断开连接
public void Disconnect()

// 连接状态
public bool IsConnected { get; }
```

#### 基本读写操作

**寄存器操作：**
```csharp
// 读取保持寄存器
public async Task<ushort[]> ReadHoldingRegistersAsync(DataDevice device)
public ushort[] ReadHoldingRegisters(DataDevice device)

// 读取输入寄存器
public async Task<ushort[]> ReadInputRegistersAsync(DataDevice device)
public ushort[] ReadInputRegisters(DataDevice device)

// 写入单个寄存器
public async Task WriteSingleRegisterAsync(DataDevice device, ushort value)
public void WriteSingleRegister(DataDevice device, ushort value)

// 写入多个寄存器
public async Task WriteMultipleRegistersAsync(DataDevice device, ushort[] values)
public void WriteMultipleRegisters(DataDevice device, ushort[] values)
```

**线圈操作：**
```csharp
// 读取线圈
public async Task<bool[]> ReadCoilsAsync(DataDevice device)
public bool[] ReadCoils(DataDevice device)

// 读取离散输入
public async Task<bool[]> ReadInputsAsync(DataDevice device)
public bool[] ReadInputs(DataDevice device)

// 写入单个线圈
public async Task WriteSingleCoilAsync(DataDevice device, bool value)
public void WriteSingleCoil(DataDevice device, bool value)

// 写入多个线圈
public async Task WriteMultipleCoilsAsync(DataDevice device, bool[] values)
public void WriteMultipleCoils(DataDevice device, bool[] values)
```

#### 高级数据类型操作

**32位整数：**
```csharp
// 读取32位整数
public async Task<int> ReadInt32Async(DataDevice device)

// 写入32位整数
public async Task WriteInt32Async(DataDevice device, int value)
```

**无符号32位整数：**
```csharp
// 读取无符号32位整数
public async Task<uint> ReadUInt32Async(DataDevice device)

// 写入无符号32位整数
public async Task WriteUInt32Async(DataDevice device, uint value)
```

**浮点数：**
```csharp
// 读取浮点数（默认CDAB字节序）
public async Task<float> ReadFloatAsync(DataDevice device)

// 读取浮点数（指定字节序）
public async Task<float> ReadFloatAsync(DataDevice device, ByteOrder byteOrder)

// 读取浮点数（交换字节序ABCD）
public async Task<float> ReadFloatSwappedAsync(DataDevice device)

// 写入浮点数
public async Task WriteFloatAsync(DataDevice device, float value)
```

**字符串：**
```csharp
// 读取字符串
public async Task<string> ReadStringAsync(DataDevice device)

// 写入字符串
public async Task WriteStringAsync(DataDevice device, string value)
```

### ModbusDataConverter 工具类

提供各种数据类型的转换功能：

```csharp
// 32位整数转换
public static int ToInt32(ushort high, ushort low)
public static ushort[] FromInt32(int value)

// 无符号32位整数转换
public static uint ToUInt32(ushort high, ushort low)
public static ushort[] FromUInt32(uint value)

// 浮点数转换
public static float ToFloat(ushort high, ushort low)
public static float ToFloat(ushort high, ushort low, ByteOrder byteOrder)
public static float ToFloatSwapped(ushort high, ushort low)
public static ushort[] FromFloat(float value)
public static ushort[] FromFloat(float value, ByteOrder byteOrder)

// 字符串转换
public static string RegistersToString(ushort[] registers, Encoding? encoding = null)
public static ushort[] FromString(string value, Encoding? encoding = null)

// 数组转换
public static float[] ToFloatArray(ushort[] registers)
public static int[] ToInt32Array(ushort[] registers)
public static ushort[] FromFloatArray(float[] values)
public static ushort[] FromInt32Array(int[] values)
```

## 使用示例

### 完整示例代码

```csharp
using ModbusHelper;
using System.IO.Ports;

class Program
{
    static async Task Main(string[] args)
    {
        try
        {
            // 1. 创建TCP连接设备
            var tcpDevice = ModbusDeviceFactory.CreateTcpDevice("192.168.1.100", 502, "PLC设备", "西门子PLC");
            
            // 2. 创建ModbusClient实例
            using var client = new ModbusClient();
            
            // 3. 连接到设备
            bool connected = await client.ConnectAsync(tcpDevice);
            if (!connected)
            {
                Console.WriteLine("连接失败！");
                return;
            }
            
            Console.WriteLine("连接成功！");
            
            // 4. 创建数据设备
            var dataDevice = ModbusDeviceFactory.CreateDataDevice(1, 100, 1, "1号", "123");
            
            // 5. 读取保持寄存器
            ushort[] registers = await client.ReadHoldingRegistersAsync(dataDevice);
            Console.WriteLine($"读取到的寄存器值: {registers[0]}");
            
            // 6. 写入单个寄存器
            await client.WriteSingleRegisterAsync(dataDevice, 12345);
            Console.WriteLine("写入寄存器成功");
            
            // 7. 读取32位整数
            dataDevice.DataLength = 2; // 32位整数需要2个寄存器
            int intValue = await client.ReadInt32Async(dataDevice);
            Console.WriteLine($"读取到的32位整数: {intValue}");
            
            // 8. 写入32位整数
            await client.WriteInt32Async(dataDevice, 123456789);
            Console.WriteLine("写入32位整数成功");
            
            // 9. 读取浮点数
            float floatValue = await client.ReadFloatAsync(dataDevice);
            Console.WriteLine($"读取到的浮点数: {floatValue}");
            
            // 10. 写入浮点数
            await client.WriteFloatAsync(dataDevice, 123.456f);
            Console.WriteLine("写入浮点数成功");
            
            // 11. 读取字符串
            dataDevice.DataLength = 10; // 字符串长度
            string stringValue = await client.ReadStringAsync(dataDevice);
            Console.WriteLine($"读取到的字符串: {stringValue}");
            
            // 12. 写入字符串
            await client.WriteStringAsync(dataDevice, "Hello Modbus");
            Console.WriteLine("写入字符串成功");
            
            // 13. 读取线圈
            bool[] coils = await client.ReadCoilsAsync(dataDevice);
            Console.WriteLine($"读取到的线圈状态: {coils[0]}");
            
            // 14. 写入线圈
            await client.WriteSingleCoilAsync(dataDevice, true);
            Console.WriteLine("写入线圈成功");
        }
        catch (ModbusException ex)
        {
            Console.WriteLine($"Modbus错误: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"其他错误: {ex.Message}");
        }
    }
}
```

### RTU 连接示例

```csharp
// 创建RTU设备
var rtuDevice = ModbusDeviceFactory.CreateRtuDevice(
    "COM1",           // 串口名称
    9600,             // 波特率
    Parity.None,      // 校验位
    8,                // 数据位
    StopBits.One,     // 停止位
    "串口PLC",        // 设备名称
    "串口通信设备"     // 设备描述
);

using var client = new ModbusClient();
bool connected = await client.ConnectAsync(rtuDevice);
```

## 错误处理

库提供了 `ModbusException` 异常类来处理 Modbus 相关的错误：

```csharp
try
{
    await client.ConnectAsync(device);
    var data = await client.ReadHoldingRegistersAsync(dataDevice);
}
catch (ModbusException ex)
{
    Console.WriteLine($"Modbus错误: {ex.Message}");
    Console.WriteLine($"内部异常: {ex.InnerException?.Message}");
}
```

## 注意事项

1. **资源管理**：建议使用 `using` 语句来确保 `ModbusClient` 资源被正确释放
2. **连接状态**：在进行读写操作前，确保设备已连接
3. **数据长度**：读取32位整数、浮点数等需要2个寄存器，字符串长度需要根据实际字符数计算
4. **字节序**：不同厂商的设备可能使用不同的字节序，请根据实际情况选择
5. **异常处理**：建议对所有 Modbus 操作进行异常处理
6. **超时设置**：可以通过设备的 `TimeoutMs` 属性设置超时时间
7. **重试机制**：可以通过设备的 `RetryCount` 属性设置重试次数

## 版本信息

- 版本：1.0.0
- 目标框架：.NET 8.0
- 支持平台：Windows、Linux、macOS 