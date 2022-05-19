using System;
using System.Linq;
using System.Numerics;
using System.Text;
using Nethereum.Hex.HexConvertors;

namespace Shared.Utils;

public static class PolyHex
{
    private static readonly IHexConvertor<BigInteger> _fromConvertor = new HexBigIntegerBigEndianConvertor();
        
    public static string ToHex(int number)
    {
        string result = number.ToString("x2"); //Convierto con el formato {0:X2}

        return result;
    }

    public static string FromHex(string hexString) => _fromConvertor.ConvertFromHex(hexString).ToString();
}