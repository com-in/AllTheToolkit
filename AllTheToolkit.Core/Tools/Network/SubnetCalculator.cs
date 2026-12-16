using System.Net;
using System.Net.Sockets;

namespace AllTheToolkit.Core.Tools.Network;

public sealed record SubnetInfo(
    string NetworkAddress,
    string BroadcastAddress,
    string SubnetMask,
    string WildcardMask,
    string FirstUsable,
    string LastUsable,
    long TotalHosts,
    long UsableHosts);

/// <summary>
/// IPv4 CIDR subnet calculator.
/// IPv4 CIDR 子网计算器。
/// </summary>
public static class SubnetCalculator
{
    public static SubnetInfo Calculate(string cidr)
    {
        if (string.IsNullOrWhiteSpace(cidr))
            throw new FormatException("Empty CIDR.");

        string[] parts = cidr.Trim().Split('/');
        if (parts.Length != 2 ||
            !IPAddress.TryParse(parts[0], out var ip) ||
            ip.AddressFamily != AddressFamily.InterNetwork ||
            !int.TryParse(parts[1], out int prefix) ||
            prefix is < 0 or > 32)
        {
            throw new FormatException("Invalid IPv4 CIDR (example: 192.168.1.10/24).");
        }

        uint ipVal = ToUInt32(ip);
        uint mask = prefix == 0 ? 0u : uint.MaxValue << (32 - prefix);
        uint wildcard = ~mask;
        uint network = ipVal & mask;
        uint broadcast = network | wildcard;

        long total = 1L << (32 - prefix);
        long usable = prefix >= 31 ? total : Math.Max(0, total - 2);

        uint first = prefix >= 31 ? network : network + 1;
        uint last = prefix >= 31 ? broadcast : broadcast - 1;

        return new SubnetInfo(
            FromUInt32(network),
            FromUInt32(broadcast),
            FromUInt32(mask),
            FromUInt32(wildcard),
            FromUInt32(first),
            FromUInt32(last),
            total,
            usable);
    }

    private static uint ToUInt32(IPAddress ip)
    {
        byte[] b = ip.GetAddressBytes();
        return ((uint)b[0] << 24) | ((uint)b[1] << 16) | ((uint)b[2] << 8) | b[3];
    }

    private static string FromUInt32(uint v)
    {
        return $"{(v >> 24) & 0xFF}.{(v >> 16) & 0xFF}.{(v >> 8) & 0xFF}.{v & 0xFF}";
    }
}
