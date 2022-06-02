namespace Shared.Dto;

public class PairDto
{
    public string PairAddr { get; set; }
    public int PairDecimals { get; set; }
    public string RouterFactoryAddr { get; set; }


    public string Token0Addr { get; set; }
    public int Token0Decimals { get; set; }

    public string Token1Addr { get; set; }
    public int Token1Decimals { get; set; }

    public string Token0Reserves { get; set; }
    public string Token1Reserves { get; set; }
}