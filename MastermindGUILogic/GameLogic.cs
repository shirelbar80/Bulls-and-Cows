using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace MastermindGUILogic
{
    public class GameLogic
    {
        public const int k_LengthOfSequence = 4;
        public const int k_MinNumberOfGuesses = 4;
        public const int k_MaxNumberOfGuesses = 10;
        private Sequence m_ChosenSequence; //the sequece of colors that the computer chose
        private int m_NumberOfGuesses = 4;

        public int NumberOfGuesses
        {
            get { return m_NumberOfGuesses; }
            set { m_NumberOfGuesses = value; }
        }

        public Sequence ChosenSequence
        {
            get { return m_ChosenSequence; }
        }

        //generates a sequence of 4 letters from the enum
        private void generateSequence()
        {
            Random rand = new Random();
            eValidColors[] computerSequence = new eValidColors[k_LengthOfSequence];
            List<eValidColors> usedLetters = new List<eValidColors>();
            
            for(int i = 0; i < k_LengthOfSequence; i++)
            {
                int randomValueInRange = rand.Next(0, 7);
                eValidColors randomLetter = (eValidColors)randomValueInRange;

                while (usedLetters.Contains(randomLetter)) //checking no duplicates
                {
                    randomValueInRange = rand.Next(0, 7);
                    randomLetter = (eValidColors)randomValueInRange;
                }

                computerSequence[i] = randomLetter;
                usedLetters.Add(randomLetter);
            }

            m_ChosenSequence = new Sequence(computerSequence);
        }

        public GameLogic() 
        {
            generateSequence();
        }

        public SequenceComparison UpdateResultOfSequence(Sequence i_SequenceFromUser)
        {
            return i_SequenceFromUser.CompareTo(m_ChosenSequence);
        }
    }
}
