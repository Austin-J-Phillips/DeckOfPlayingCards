using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeckOfPlayingCards
{
    internal class Card
    {
        public string Face { get; }
        public string Color { get; }
        public string Suit { get; }
        public int Value { get; }

        // 4:Arguement constructor
        public Card(string face, string color, string suit, int value)
        {
            // Assigning paramerters to respective members
            this.Face = face;
            this.Color = color;
            this.Suit = suit;
            this.Value = value;
        }// end method

        // Returns detailed string representation
        public string ToLongString()
        {
            return $"{this.Face} of {this.Suit} " +
                $"{this.Color} ({this.Value})";
        }

        // Returns string reporesentation
        public override string ToString()
        {
            return $"{this.Face} of {this.Suit}";
        }// end method
    }
}
