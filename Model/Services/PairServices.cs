using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using Model.Data;
using Shared.Dto;

namespace Model.Services;

public class PairServices : IPairServices
{
    private readonly ExplorerContext _context;
    private readonly IMapper _mapper;

    public PairServices(ExplorerContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<IEnumerable<PairDto>> GetPairs(string factoryAddr, int positionFrom, int ammounToTake)
    {
        List<Pair> pairs = await _context.Pairs.Where(p => p.RouterFactoryAddr == factoryAddr)
            .Skip(positionFrom).Take(ammounToTake).ToListAsync();

        return _mapper.Map<List<PairDto>>(pairs) ?? new List<PairDto>();
    }

    public async Task<int> GetPairsCount(string factoryAddr)
    {
        int result;

        try
        {
            result = await _context.Pairs.Where(p => p.RouterFactoryAddr == factoryAddr).CountAsync();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"PairsCount for Factory: {factoryAddr} coulnt be obtained, so we assume its 0. \n");
            result = 0;
        }

        return result;
    }

    public async Task<bool> SavePairs(IEnumerable<Pair> pairsToSave)
    {
        var toSave = pairsToSave as Pair[] ?? pairsToSave.ToArray();
        if (pairsToSave is null || !toSave.Any())
            return false;

        await _context.Pairs.AddRangeAsync(toSave);
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> PairExists(string pairAddr) => await _context.Pairs.AnyAsync(p => p.PairAddr == pairAddr);

    public async Task<PairDto?> GetPairDataFromAddr(string pairAddr)
    {
        if (await PairExists(pairAddr))
            return await
                _context.Pairs
                    .Where(p => p.PairAddr == pairAddr)
                    .ProjectTo<PairDto>(_mapper.ConfigurationProvider)
                    .FirstOrDefaultAsync();

        return null;
    }

    public async Task<string[]?> GetAllPairs(string factoryAddr)
    {
        if (await GetPairsCount(factoryAddr) != 0)
            return await
                _context.Pairs
                    .Where(p => p.RouterFactoryAddr == factoryAddr && p.PairDecimals == 0)
                    .Select(p => p.PairAddr) // This will speed up a lot
                    .ToArrayAsync(); // Heavy!

        return null;
    }

    public async Task<bool> UpdatePairReserves(string pairAddr, List<string> parsedReserves)
    {
        Pair? pairObj = await _context.Pairs
            .Where(p => p.PairAddr == pairAddr).FirstOrDefaultAsync();

        if (pairObj is null)
            return false;

        pairObj.Token0Reserves = parsedReserves[0];
        pairObj.Token1Reserves = parsedReserves[1];

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> UpdatePairDecimals(string pairAddr, TempDecimals decimals)
    {
        Pair? pairObj = await _context.Pairs
            .Where(p => p.PairAddr == pairAddr).FirstOrDefaultAsync();

        if (pairObj is null)
            return false;

        pairObj.PairDecimals = decimals.PairDecimals;
        pairObj.Token0Decimals = decimals.Token0Decimals;
        pairObj.Token1Decimals = decimals.Token1Decimals;

        await _context.SaveChangesAsync();
        return true;
    }
}