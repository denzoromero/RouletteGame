using RouletteGame.Models;
using RouletteGame.Services.Interfaces;

namespace RouletteGame.Services
{
    internal class FullNumberService() : IFullNumberService
    {

        public async Task<int> PlayFullNumberBet(int UserBetNo, int BetNo)
        {
            if (UserBetNo < 0) throw new ArgumentException("UserBetNo is invalid");

            if (BetNo < 0) throw new ArgumentException("Number Bet is invalid");

            FullNumberBet fullbet = new FullNumberBet();

            if (UserBetNo == 0 && BetNo == 0) return fullbet.GetPrize(UserBetNo);

            if (UserBetNo == BetNo) return fullbet.GetPrize(UserBetNo);

            return 0;

        }
    }
}
