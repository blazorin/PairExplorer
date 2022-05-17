using System.ComponentModel.DataAnnotations;

namespace Model.Data;

public class Pair
{
    //[Key]
    public string PairAddr { get; set; } //key
    public string RouterFactoryAddr { get; set; }

    public string Token0Addr { get; set; }
    public string Token1Addr { get; set; }
    
    public string Token0Reserves { get; set; }
    public string Token1Reserves { get; set; }
    
}