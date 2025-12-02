using RouletteGame.Models;

namespace RouletteGame.Services
{
    internal class EvenOddBetService
    {
        public async Task<int> PlayEvenOddBet(int UserBetNo, int BetNo)
        {
            if (UserBetNo < 0) throw new ArgumentException("UserBetNo is invalid");

            if (BetNo < 0) throw new ArgumentException("Number Bet is invalid");

            FullNumberBet fullbet = new FullNumberBet();

            if (UserBetNo == 0 && BetNo == 0) return fullbet.GetPrize(UserBetNo);



        }

    }
}
