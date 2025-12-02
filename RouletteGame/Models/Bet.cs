using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RouletteGame.Models
{
    internal class Bet
    {
        public required BetType BetType { get; set; }
        public int Amount { get; set; }

    }

    internal class BetType
    {
        public enum BetTypeEnum { EvenOddBet, FullNumberBet, ColumnBet }
    }
    
    internal class FullNumberBet : CommonProperties
    {
        public FullNumberBet() 
        {
            multiplier = 36;
        }

        public int GetPrize(int betValue)
        {
            return betValue * multiplier;
        }
    }

    internal class EvenOddBet : CommonProperties
    {
        public EvenOddBet()
        {
            multiplier = 2;
        }

        public int GetPrize(int betValue)
        {
            return betValue * multiplier;
        }
    }

    internal class ColumnBet : CommonProperties
    {
        public ColumnBet()
        {
            multiplier = 3;
        }

        public int GetPrize(int betValue)
        {
            return betValue * multiplier;
        }
    }

    internal class CommonProperties
    {
        public int multiplier { get; set; }
        public int prize { get; set; }
    }

}
