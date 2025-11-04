using CardGame_CLI;
using Microsoft.VisualStudio.TestPlatform.CommunicationUtilities;
using System.Security.AccessControl;
using Xunit;

namespace CardGame_Test
{
    public class UnitTest1
    {
        [Fact]
        public void isJoker_TestTrue()
        {
            Assert.True(CardGame_Prog.isJoker("JR"));
        }

        [Theory]
        [InlineData("AC")]
        [InlineData("2D")]
        [InlineData("3H")]
        [InlineData("4S")]
        [InlineData("5K")]
        [InlineData("JL")]
        public void isJoker_TestFalse(string card)
        {
            Assert.False(CardGame_Prog.isJoker(card));
        }

        [Theory]
        [InlineData("AC",1)]
        [InlineData("2D",2)]
        [InlineData("3H",3)]
        [InlineData("4S",4)]
        [InlineData("5K",0)]
        [InlineData("JL",0)]
        public void getSuit_TestEquals(string card, int expected_suit)
        {
            int suit = CardGame_Prog.getSuit(card[1]);

            Assert.Equal(suit, expected_suit);
        }

        [Theory]
        [InlineData("AC",14)]
        [InlineData("2D",2)]
        [InlineData("3H",3)]
        [InlineData("4S",4)]
        [InlineData("5C",5)]
        [InlineData("6D",6)]
        [InlineData("7H",7)]
        [InlineData("8S",8)]
        [InlineData("9C",9)]
        [InlineData("TD",10)]
        [InlineData("JH",11)]
        [InlineData("QS",12)]
        [InlineData("KC",13)]
        public void getValue_TestEquals(string card, int expected_value)
        {
            int value = CardGame_Prog.getValue(card[0]);

            Assert.Equal(value, expected_value);
        }

        [Theory]
        [InlineData("AC,2D,3H", new[] {"AC","2D","3H"} ) ]
        [InlineData("4S,5K,JL", new[] {"4S","5K","JL"} ) ]
        [InlineData("5K/TS", new[] {"5K/TS"} ) ]
        [InlineData("JL|JL", new[] {"JL|JL"} ) ]
        public void InputParser_TestEquals(string msg, string[] expected_cards)
        {
            var cards = CardGame_Prog.InputParser(msg);

            Assert.Equal(expected_cards, cards);
        }

        public static IEnumerable<object[]> GetCardData()
        {
            yield return new object[]
            {
                new List<string> { "2C" },2
            };
            yield return new object[]
            {
                new List<string> { "2D" }, 4
            };
            yield return new object[]
            {
                new List<string> { "2H" }, 6
            };
            yield return new object[]
            {
                new List<string> { "2S" }, 8
            };
            yield return new object[]
            {
                new List<string> { "TC" }, 10
            };
            yield return new object[]
            {
                new List<string> { "JC" }, 11
            };
            yield return new object[]
            {
                new List<string> { "QC" }, 12
            };
            yield return new object[]
            {
                new List<string> { "KC" }, 13
            };
            yield return new object[]
            {
                new List<string> { "AC" }, 14
            };
            yield return new object[]
            {
                new List<string> { "3C", "4C" }, 7
            };
            yield return new object[]
            {
                new List<string> { "TC", "TD", "TH" , "TS" }, 100
            };
            yield return new object[]
            {
                new List<string> { "JR" }, 0
            };
            yield return new object[]
            {
                new List<string> { "JR", "JR" }, 0
            };
            yield return new object[]
            {
                new List<string> { "2C", "JR" }, 4
            };
            yield return new object[]
            {
                new List<string> { "JR", "2C", "JR" }, 8
            };
            yield return new object[]
            {
                new List<string> { "TC", "TD", "JR" , "TH", "TS" }, 200
            };
            yield return new object[]
            {
                new List<string> { "TC", "TD", "JR" , "TH", "TS", "JR" }, 400
            };
        }

        [Theory]
        [MemberData(nameof(GetCardData))]
        public void CardProcess_TestEquals(List<string> cards, int expected_score)
        {
            int score = CardGame_Prog.CardProcess(cards);

            Assert.Equal(score, expected_score);
        }

        public static IEnumerable<object[]> DupeHandData()
        {
            yield return new object[]
            {
                new List<string> { "3C", "3C" }, -3
            };
            
            yield return new object[]
            {
                new List<string> { "3C", "4C" }, 0
            };
            yield return new object[]
            {
                new List<string> { "TC", "TD", "TH" , "TS" }, 0
            };
            yield return new object[]
            {
                new List<string> { "JR" }, 0
            };
            yield return new object[]
            {
                new List<string> { "JR", "JR" }, 0
            };
            yield return new object[]
            {
                new List<string> { "JR", "JR", "JR", "4C" }, -4
            };
            yield return new object[]
            {
                new List<string> { "JR", "JR", "4C", "4C" }, -3
            };
            yield return new object[]
            {
                new List<string> { "JR", "JR", "JR", "4C" , "4C" }, -4
            };
            yield return new object[]
            {
                new List<string> { "4C", "4C", "JR", "JR" , "JR" }, -3
            };
            yield return new object[]
            {
                new List<string> { "" }, 0
            };
            yield return new object[]
            {
                new List<string> { }, 0
            };

        }

        [Theory]
        [MemberData(nameof(DupeHandData))]
        public void DuplicateChecker_TestEquals(List<string> cards, int expected_outcome)
        {
            int result = CardGame_Prog.DuplicateChecker(cards);
            Assert.Equal(result, expected_outcome);
        }
    }
}