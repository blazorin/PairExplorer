using Model.Data;

namespace Model.Services;

public interface IPairServices
{
    Task<IEnumerable<Pair>> GetPairs(string factoryAddr, int indexFrom, int indexTo);

    Task<int> GetPairsCount(string factoryAddr);

    Task<bool> SavePairs(IEnumerable<Pair> pairsToSave);

}