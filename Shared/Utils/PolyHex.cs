using System;
using System.Linq;
using System.Text;

namespace Shared.Utils;

public static class PolyHex
{
    public static string ToHex(int number)
    {
        string result = number.ToString("x2"); //Convierto con el formato {0:X2}

        return result;
    }
}