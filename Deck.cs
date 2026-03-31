using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeckOfPlayingCards
{
    internal class Deck
    {
        // constant variable and create list
        private const int NUMBER_OF_CARDS = 52;
        private List<Card> _deckOfCards = new List<Card>();

        public int NumCardsInDeck
        {
            get { return _deckOfCards.Count; }
        }// end method

        public Deck(bool buildDeck = true)
        {
            // Initialize the list with the capacity of NUMBER_OF_CARDS
            _deckOfCards = new List<Card>(NUMBER_OF_CARDS);

            if (buildDeck)
            {
                BuildDeck();
                Shuffle();
            }
        }// end method

        private void BuildDeck()
        {
            _deckOfCards.Clear();

            string[] faces = { "2", "3", "4", "5", "6", "7", "8", "9",
                           "10", "Jack", "Queen", "King", "Ace" };
            string[] suits = { "Hearts", "Diamonds", "Clubs", "Spades" };
            string[] colors = { "Red", "Black" };
            int[] values = { 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14 };

            // Populate deck with Card objects
            for (int i = 0; i < NUMBER_OF_CARDS; i++)
            {
                _deckOfCards.Add(new Card(faces[i % 13], colors[i / 26], suits[i / 13], values[i % 13]));
            }
        }// end method

        public void Shuffle(int numberOfShuffles = 5)
        {
            Random rnd = new Random();

            // Shuffle number of times
            for (int s = 0; s < numberOfShuffles; s++)
            {
                for (int i = _deckOfCards.Count - 1; i >= 0; i--)
                {
                    int randomIndex = rnd.Next(i + 1);
                    Card temp = _deckOfCards[i];
                    _deckOfCards[i] = _deckOfCards[randomIndex];
                    _deckOfCards[randomIndex] = temp;
                }
            }
        }// end method

        // Returns the "top" card in the _deckOfCards array
        public Card DealCard()
        {
            if (_deckOfCards.Count > 0)
            {
                Card topCard = _deckOfCards[_deckOfCards.Count - 1];
                _deckOfCards.RemoveAt(_deckOfCards.Count - 1);
                return topCard;
            }
            else
            {
                throw new InvalidOperationException("No cards remaining in the deck.");
            }
        }// end method

        // Overrides default ToString() method to return the number of cards remaining in the deck
        public override string ToString()
        {
            return $"{NumCardsInDeck} cards remaining in the deck.";
        }// end method
    }
}
