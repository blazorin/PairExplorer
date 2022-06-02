using Model.Data;
using Shared.Dto;

namespace Model.Services;

public interface IPairServices
{
    Task<IEnumerable<PairDto>> GetPairs(string factoryAddr, int positionFrom, int ammounToTake);

    Task<int> GetPairsCount(string factoryAddr);

    Task<bool> SavePairs(IEnumerable<Pair> pairsToSave);

    Task<bool> PairExists(string pairAddr);

    Task<PairDto?> GetPairDataFromAddr(string pairAddr);

    Task<string[]?> GetAllPairs(string factoryAddr);

    Task<bool> UpdatePairReserves(string pairAddr, List<string> parsedReserves);
    Task<bool> UpdatePairDecimals(string pairAddr, TempDecimals decimals);
}