using System;
using System.Linq;
using System.Text;

namespace Shared.Utils;

public static class PolyHex
{
    public static string ToHex(int number) => number.ToString("X2"); //Convierto con el formato {0:X2}
}