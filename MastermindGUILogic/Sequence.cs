using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static MastermindGUILogic.GameLogic;

namespace MastermindGUILogic
{
    public class Sequence
    {
        private readonly eValidColors[] r_Sequence;

        public Sequence(eValidColors[] i_CurrentSequence)   //ctor
        {
            r_Sequence = i_CurrentSequence;
        }

        public eValidColors[] CurrentSequence
        {
            get { return r_Sequence;}
        }

        public SequenceComparison CompareTo(Sequence i_OtherSequence)
        {
            int numberOfCorrectPositionLetters = 0;
            int numberOfWrongPositionLetters = 0;
            bool[] matchedInTheChosenSequence = new bool[k_LengthOfSequence];
            bool[] matchedInTheUserSequence = new bool[k_LengthOfSequence];
            SequenceComparison comparisonOfTheSequences;

            for (int i = 0; i < k_LengthOfSequence; i++)
            {
                if (i_OtherSequence.r_Sequence[i] == this.r_Sequence[i])
                {
                    numberOfCorrectPositionLetters++;
                    matchedInTheChosenSequence[i] = true;
                    matchedInTheUserSequence[i] = true;
                }
            }

            for (int i = 0; i < k_LengthOfSequence; i++)
            {
                if (matchedInTheUserSequence[i])
                {
                    continue;
                }

                for (int j = 0; j < k_LengthOfSequence; j++)
                {
                    if (!matchedInTheChosenSequence[j] && i_OtherSequence.r_Sequence[i] == this.r_Sequence[j])
                    {
                        numberOfWrongPositionLetters++;
                        matchedInTheChosenSequence[j] = true;
                        break;
                    }
                }
            }

            comparisonOfTheSequences.m_RightPositionAndColor = numberOfCorrectPositionLetters;
            comparisonOfTheSequences.m_NotInTheRightPosition = numberOfWrongPositionLetters;

            return comparisonOfTheSequences;
        }
    }
}