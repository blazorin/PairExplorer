using Model.Data;

namespace Model.Utils;

public static class Essentials
{
    public static IEnumerable<Pair> StringPairsToPairObject(IEnumerable<string> stringPairs, string factoryAddr)
    {
        List<Pair> convertedPairs = new();

        foreach (string elem in stringPairs)
        {
            Pair pairObj = new ();
            string[] splittedElem = elem.Split("0x");

            splittedElem[1] = splittedElem[1].Remove(splittedElem[1].Length - 1);
            
            pairObj.PairAddr = "0x" + splittedElem[1];
            pairObj.Token0Addr = "0x" + splittedElem[2];
            pairObj.Token1Addr = "0x" + splittedElem[3];
            pairObj.Token1Addr = pairObj.Token1Addr[..42];

            pairObj.RouterFactoryAddr = factoryAddr;
            
            pairObj.Token0Reserves = "0";
            pairObj.Token1Reserves = "0"; //just initialize them
            
            convertedPairs.Add(pairObj);
        }

        return convertedPairs;
    }
}