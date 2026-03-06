using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MastermindGUILogic;

namespace MastermindGUIUI
{
    public partial class NumberOfGuessesSetup : Form
    { 
        private int m_Chances = MastermindGUILogic.GameLogic.k_MinNumberOfGuesses;
        private GameBoard m_Board;

        public int Chances
        {
            get { return m_Chances;}
        }

        public NumberOfGuessesSetup(GameBoard i_Board)
        {
            m_Board = i_Board;
            InitializeComponent();
            this.NumberOfChancesButton.Text = $"Number of chances: {GameLogic.k_MinNumberOfGuesses}";
        }

        private void startButton_Click(object sender, EventArgs e)
        {
            Hide();
            m_Board.SetupGameBoard(m_Chances);
            m_Board.ShowDialog();
            Close();
        }

        private void numberOfChancesButton_Click(object sender, EventArgs e)
        {
            m_Chances++;
            if (m_Chances > MastermindGUILogic.GameLogic.k_MaxNumberOfGuesses)
            {
                m_Chances = MastermindGUILogic.GameLogic.k_MinNumberOfGuesses;
            }

            NumberOfChancesButton.Text = $"Number of chances: {m_Chances}";
        }
    }
}