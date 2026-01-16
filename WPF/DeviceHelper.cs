using System.Net.Mail;
using System.Net.NetworkInformation;
using System.Net.Sockets;

namespace WPF
{
    public static class DeviceHelper
    {
        public static string GetMacAddress()
        {
            string macAddress = string.Empty;
            foreach (var nic in NetworkInterface.GetAllNetworkInterfaces())
            {
                if (nic.OperationalStatus == OperationalStatus.Up &&
            (nic.NetworkInterfaceType == NetworkInterfaceType.Ethernet ||
             nic.NetworkInterfaceType == NetworkInterfaceType.Wireless80211))
                {
                    // Get the physical address
                    PhysicalAddress physicalAddress = nic.GetPhysicalAddress();
                    byte[] bytes = physicalAddress.GetAddressBytes();

                    // Format the address into a readable string (e.g., "AA:BB:CC:DD:EE:FF")
                    macAddress = BitConverter.ToString(bytes);

                    // Optional: break after finding the first suitable interface
                    break;
                }
            }

            return macAddress;
        }
    }
}
