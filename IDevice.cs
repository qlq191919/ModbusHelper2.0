namespace ModbusHelper
{
    public interface IDevice
    {
        byte SlaveAddress
        {
            get; set;
        } // Modbus从站地址

        ushort StartAddress
        {
            get; set;
        } // 起始地址
        ushort DataLength
        {
            get; set;
        }  // 数据长度
    }
}
