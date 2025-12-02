using RouletteGame.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RouletteGame.Services.Interfaces
{
    internal interface IFullNumberService
    {
        Task<int> PlayFullNumberBet(int UserBetNo, int BetNo);
    }
}
