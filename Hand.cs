using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeckOfPlayingCards
{
    internal class Hand
    {
        // declare variable
        private List<Card> _handOfCards = new List<Card>();

        public int NumCardsInHand
        {
            get { return _handOfCards.Count; }
        }// end method

        public Hand()
        {
            _handOfCards = new List<Card>();
        }// end method

        public void AddCard(Card card)
        {
            _handOfCards.Add(card);
            SortHand();
        }// end method

        public List<Card> GetCards()
        {
            SortHand();
            return _handOfCards;
        }// end method

        private void SortHand()
        {
            // Bubble sorting algorithm to sort cards based on their value
            for (int i = 0; i < _handOfCards.Count - 1; i++)
            {
                for (int j = 0; j < _handOfCards.Count - i - 1; j++)
                {
                    if (_handOfCards[j].Value > _handOfCards[j + 1].Value)
                    {
                        // Swap cards
                        Card temp = _handOfCards[j];
                        _handOfCards[j] = _handOfCards[j + 1];
                        _handOfCards[j + 1] = temp;
                    }// end if
                }// end for
            }// end for
        }// end method

        public override string ToString()
        {
            SortHand();
            string handString = "";

            foreach (Card card in _handOfCards)
            {
                handString += $"{card}\n";
            }
            return handString.Trim();
        }// end method
    }
}
