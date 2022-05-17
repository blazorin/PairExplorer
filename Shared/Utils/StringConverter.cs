namespace Shared.Utils;

public static class StringConverter
{
    public static List<string> Split(string str, int offset)
    {
        List<string> splitted = new();

        if (string.IsNullOrEmpty(str) || ((str.Length % offset) != 0))
            return splitted;
        
        for (int i = 0; i < (str.Length/offset); ++i) {
            splitted.Add(str.Substring(i*offset, offset));
        }

        return splitted;
    }
    
    public static string hexToASCII(String hex)
    {
        // initialize the ASCII code string as empty.
        string ascii = "";
 
        for (int i = 0; i < hex.Length; i += 2)
        {
 
            // extract two characters from hex string
            string part = hex.Substring(i, 2);
 
            // change it into base 16 and
            // typecast as the character
            char ch = (char)Convert.ToInt32(part, 16);;
 
            // add this char to final ASCII string
            ascii = ascii + ch;
        }
        
        return ascii;
    }

    public static IEnumerable<string> ASCIIClean(string ascii)
    {
        List<string> asciiSplit = StringConverter.Split(ascii, 64);
        
        asciiSplit.RemoveRange(0, 7); // del index 0 al index 6
        
        for (int index = 0; index < asciiSplit.Count - 1; index++)
        {
            string elem = asciiSplit[index];   
            
            /*if ((elem.find("0x") <= elem.size() - 1) && (elem.find('U') <= elem.size() - 1)) {
                elem = elem.substr(elem.find("0x"), elem.size() - 1);
             }*/

        switch (index) {

            case 0:
                elem = elem.Substring(elem.IndexOf("0x", StringComparison.Ordinal), elem.Length);
                break;
            case 1:
                asciiSplit[0] += elem;
                elem = "";
                break;
            case 2:
                asciiSplit[0] += elem.Substring(0, 31);
                elem = "";
                break;
            case 3:
                asciiSplit[1] += elem;
                elem = "";
                break;
            case 4:
                asciiSplit[1] += elem.Substring(0, elem.Length - 1);
                elem = "";
                break;
            case 5:
                asciiSplit[2] += elem.Substring(elem.IndexOf("0x", StringComparison.Ordinal), elem.Length);
                elem = "";
                break;
            case 6:
                asciiSplit[2] += elem;
                elem = "";
                break;
            case 7:
                asciiSplit[2] += elem.Substring(0, 31);
                elem = "";
                break;
            case 8:
                asciiSplit[3] += elem;
                elem = "";
                break;
            case 9:
                asciiSplit[3] += elem.Substring(0, elem.Length - 1);
                elem = "";
                break;
            case 10:
                asciiSplit[4] += elem.Substring(elem.IndexOf("0x", StringComparison.Ordinal), elem.Length);
                elem = "";
                break;
            case 11:
                asciiSplit[4] += elem;
                elem = "";
                break;
            case 12:
                asciiSplit[4] += elem.Substring(0, 31);
                elem = "";
                break;
            case 13:
                asciiSplit[5] += elem;
                elem = "";
                break;
            case 14:
                asciiSplit[5] += elem.Substring(0, elem.Length - 1);
                elem = "";
                break;
            case 15:
                asciiSplit[6] += elem.Substring(elem.IndexOf("0x", StringComparison.Ordinal), elem.Length);
                elem = "";
                break;
            case 16:
                asciiSplit[6] += elem;
                elem = "";
                break;
            case 17:
                asciiSplit[6] += elem.Substring(0, 31);
                elem = "";
                break;
            case 18:
                asciiSplit[7] += elem;
                elem = "";
                break;
            case 19:
                asciiSplit[7] += elem.Substring(0, elem.Length - 1);
                elem = "";
                break;
            case 20:
                asciiSplit[8] += elem.Substring(elem.IndexOf("0x", StringComparison.Ordinal), elem.Length);
                elem = "";
                break;
            case 21:
                asciiSplit[8] += elem;
                elem = "";
                break;
            case 22:
                asciiSplit[8] += elem.Substring(0, 31);
                elem = "";
                break;
            case 23:
                asciiSplit[9] += elem;
                elem = "";
                break;
            case 24:
                asciiSplit[9] += elem.Substring(0, elem.Length - 1);
                elem = "";
                break;
            default:
                break;
            
        }
        
         // as is copied by value in this case, not by reference like on C++
         asciiSplit[index] = elem;
         
        }
        
        // remove unused elems
        asciiSplit = asciiSplit.Where(s => !string.IsNullOrEmpty(s)).Distinct().ToList();

        return asciiSplit;
    }

}