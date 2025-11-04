namespace CardGame_CLI
{
    public class CardGame_Prog
    {
        static void Main(string[] args)
        {
            string user_input_msg;
            while (true)
            { 
                Console.WriteLine("\nSameer Ahmad - C# Engineer - Card Game Coding Exercise");
                Console.WriteLine("Please type in the cards the cards you have");

                user_input_msg = Console.ReadLine();

                int score = 0;

                if ( user_input_msg != null )
                {
                    var cards_list = InputParser(user_input_msg); // Converts Input Message into a List of separated values
                    score = CardProcess(cards_list); // Checks the list of cards to check for validity and calculates score if valid

                    switch (score)
                    {
                        case -1: // Input Message Wrong
                            Console.WriteLine("Invalid Input String");
                            break;
                        case -2: // Card not real
                            Console.WriteLine("Card not recognized");
                            break;
                        case -3: // More than 1 playing card
                            Console.WriteLine("Card can not be duplicated");
                            break;
                        case -4: // More than 2 Jokers
                            Console.WriteLine("Hand has more than 2 Jokers");
                            break;
                        default: // Valid Hand, prints score
                            Console.WriteLine("Your Card Score is: " + score);
                            break;
                    }

                }
            }
            
        }

        // Converts the csv message into a list of strings
        public static List<string> InputParser(string input_msg)
        {
            var values = input_msg.Split(','); // Splits message by ,

            List<string> output_cards = new List<string>();
            foreach(var value in values)
            {
                output_cards.Add(value.Trim()); // Removes any white spaces from either side, adds the result into the list
            }

            return output_cards;
        }

        public static int DuplicateChecker (List<string> CardList)
        {

            if (CardList == null || CardList.Count == 0) // Check if there is anyhing to check
                return 0;

            var seen_card = new HashSet<string>(StringComparer.OrdinalIgnoreCase); // Only stores unique cards
            int JokerCount = 0; // Stores the number of jokers in the list

            foreach (var card in CardList)
            {
                // Check for Joker Duplicates
                if (card.Equals("JR", StringComparison.OrdinalIgnoreCase))
                {
                    JokerCount++;
                    if (JokerCount > 2)
                    {
                        return -4; // Error message for Joker msg
                    }
                    continue;
                }
                // Check for standard card duplicates
                if (!seen_card.Add(card))
                {
                    return -3; // Error message for standard card dupe
                }

            }

            return 0; // No Duplicates
        }

        // Error Checking the Card List then calculating the score
        public static int CardProcess(List<string> list_of_cards)
        {
            int score = 0;
            // All cards have a string length of 2, if wrong then error out
            foreach (string cards in list_of_cards)
            {
                if (cards.Length != 2) 
                {
                    return -1;
                }
            }

            score = DuplicateChecker(list_of_cards); // Check for invalid duplicates

            if (score != 0)  return score; // Return error to output, does not need to calculate score

            // Go through each card in the list now and with card error checking

            int NumberOfJokers = 0;
            int ValuePoint = 0;
            int SuitMulti = 0;

            foreach (string card in list_of_cards)
            {
                if (isJoker(card)) // Checks for Joker Card to be added at the end
                {
                    NumberOfJokers++;
                    continue;
                }

                ValuePoint = getValue(card[0]); // First Character is value
                SuitMulti = getSuit(card[1]); // Second Character is suit multiplier

                if ((ValuePoint == 0) || (SuitMulti == 0)) { return -2; } // Errors in Suit or Value

                score += (ValuePoint * SuitMulti); // Adds card value to running total
            }

            // Every joker doubles the score
            score = score * (int)(Math.Pow(2,NumberOfJokers));

            return score;
        }

        public static bool isJoker(string card)
        {
            if (card == "JR") return true;

            return false;
        }

        public static int getSuit(char card_suit)
        {
            switch(card_suit)
            {
                case 'C':
                    return 1; // Multiply x1
                case 'D':
                    return 2; // Multiply x2
                case 'H':
                    return 3; // Multiply x3
                case 'S':
                    return 4; // Multiply x4
                default:
                    return 0; // Invalid Suit
            }
        }

        public static int getValue(char card_value)
        {
            switch (card_value)
            {
                case 'A':
                    return 14; // Ace: +14
                case '2':
                    return 2; // +2
                case '3':
                    return 3; // +3
                case '4':
                    return 4; // +4
                case '5':
                    return 5; // +5
                case '6':
                    return 6; // +6
                case '7':
                    return 7; // +7
                case '8':
                    return 8; // +8
                case '9':
                    return 9; // +9
                case 'T':
                    return 10; // Ten: +10
                case 'J':
                    return 11; // Jack: +11
                case 'Q':
                    return 12; // Queen: +12
                case 'K':
                    return 13; // King: +13
                default:
                    return 0; // Invalid Value
            }
        }
    }
}
