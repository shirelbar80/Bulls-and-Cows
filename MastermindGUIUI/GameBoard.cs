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
    public partial class GameBoard : Form
    {
        private GameLogic m_Logic;
        private int m_CurrentGuess = 0;
        private Button[,] m_GuessButtons;
        private Button[] m_SubmitButtons;
        private Button[,] m_ResultButtons;
        private ColorSelection m_ColorSelection;

        public GameBoard(GameLogic i_GameLogic, ColorSelection i_selectionForm)
        {
            m_Logic = i_GameLogic;
            m_ColorSelection = i_selectionForm;
            InitializeComponent();
        }

        public void SetupGameBoard(int i_NumberOfGuesses)
        {
            m_Logic.NumberOfGuesses = i_NumberOfGuesses;
            createGameBoard();
        }

        private void createGameBoard()
        {
            m_GuessButtons = new Button[m_Logic.NumberOfGuesses, GameLogic.k_LengthOfSequence]; //number of guesses total buttons
            m_SubmitButtons = new Button[m_Logic.NumberOfGuesses];   //arrow button
            m_ResultButtons = new Button[m_Logic.NumberOfGuesses, GameLogic.k_LengthOfSequence]; //result 4 little buttons
            int baseX = SequenceButton1.Left;
            int baseY = SequenceButton1.Bottom + 10;
            int buttonSize = 42;
            int spacing = SequenceButton2.Left - SequenceButton1.Right;

            for (int row = 0; row < m_Logic.NumberOfGuesses; row++)
            {
                // 4 guess buttons
                for (int col = 0; col < GameLogic.k_LengthOfSequence; col++)
                {
                    Button guessBtn = new Button();

                    guessBtn.Size = SequenceButton1.Size;
                    guessBtn.Location = new Point(baseX + col * (buttonSize + spacing), baseY + row * 50);
                    guessBtn.BackColor = Color.White;
                    guessBtn.Click += guessButton_Click;
                    this.Controls.Add(guessBtn);
                    guessBtn.Enabled = (row == 0);
                    m_GuessButtons[row, col] = guessBtn;
                }

                // Submit arrow button
                Button submitBtn = new Button();

                submitBtn.Text = "-->>";
                submitBtn.Size = new Size(buttonSize, buttonSize);
                submitBtn.Location = new Point(baseX + GameLogic.k_LengthOfSequence * (buttonSize + spacing), baseY + row * 50);
                submitBtn.Enabled = false;
                submitBtn.Click += submitButton_Click;
                this.Controls.Add(submitBtn);
                m_SubmitButtons[row] = submitBtn;
                // 4 result indicators
                for (int res = 0; res < GameLogic.k_LengthOfSequence; res++)
                {
                    Button resultBtn = new Button();
                    int offsetX = (res % 2) * 25;  // 0 or 25
                    int offsetY = (res / 2) * 25;  // 0 or 25

                    resultBtn.Size = new Size(20, 20);
                    resultBtn.Location = new Point(baseX + 5 * (buttonSize + spacing) + offsetX, baseY + row * 50 + offsetY);
                    resultBtn.Enabled = false;
                    this.Controls.Add(resultBtn);
                    m_ResultButtons[row, res] = resultBtn;
                }
            }

            //change board size dynamicly
            int lastRowY = baseY + (m_Logic.NumberOfGuesses - 1) * 50;
            int desiredHeight = lastRowY + buttonSize + 10;

            this.ClientSize = new Size(this.ClientSize.Width, desiredHeight);
        }

        private void guessButton_Click(object sender, EventArgs e)
        {
            Button buttonThatWasClicked = sender as Button;

            m_ColorSelection.ShowDialog(); //pick a color
            string selectedColor = m_ColorSelection.SelectedColor.ToString();

            buttonThatWasClicked.BackColor = Color.FromName(selectedColor);
            buttonThatWasClicked.Tag = selectedColor;
            //checking if submit btn should be enabled
            bool allChosen = true;

            for (int i = 0; i < GameLogic.k_LengthOfSequence; i++)
            {
                if (this.m_GuessButtons[m_CurrentGuess, i].Tag == null)
                {
                    allChosen = false;
                    break;
                }
            }

            if (allChosen)
            {
                this.m_SubmitButtons[m_CurrentGuess].Enabled = true;
            }
        }

        private void submitButton_Click(object sender, EventArgs e)
        {
            Button submitBtn = sender as Button;

            eValidColors[] currentGuess = new eValidColors[GameLogic.k_LengthOfSequence];
            HashSet<eValidColors> usedColors = new HashSet<eValidColors>();

            for (int col = 0; col < GameLogic.k_LengthOfSequence; col++)
            {
                eValidColors currentColor = (eValidColors)Enum.Parse(typeof(eValidColors), m_GuessButtons[m_CurrentGuess, col].Tag.ToString());
                if (!usedColors.Add(currentColor))
                {
                    MessageBox.Show("Each color must be unique.");

                    return;
                }

                currentGuess[col] = currentColor;
            }

            updateResultButtons(currentGuess, out bool wonGame);
            // Disable current row
            for (int col = 0; col < GameLogic.k_LengthOfSequence; col++)
            {
                m_GuessButtons[m_CurrentGuess, col].Enabled = false;
            }

            submitBtn.Enabled = false;
            // Win or lose condition
            if (wonGame || m_CurrentGuess >= m_Logic.NumberOfGuesses - 1)
            {
                //show correct sequence instead of black
                revealCorrectSequence();
                disableBoard();
            }
            else
            {
                m_CurrentGuess++;
                // Enable next row
                for (int col = 0; col < GameLogic.k_LengthOfSequence; col++)
                {
                    m_GuessButtons[m_CurrentGuess, col].Enabled = true;
                }
            }
        }

        private void disableBoard()
        {
            for (int row = 0; row < m_Logic.NumberOfGuesses; row++)
            {
                for (int col = 0; col < GameLogic.k_LengthOfSequence; col++)
                {
                    m_GuessButtons[row, col].Enabled = false;
                }

                m_SubmitButtons[row].Enabled = false;
            }
        }
       
        private void revealCorrectSequence()
        {
            Sequence correctSequence = m_Logic.ChosenSequence;
            eValidColors[] colorSequence = correctSequence.CurrentSequence;

            SequenceButton1.BackColor = Color.FromName(colorSequence[0].ToString());
            SequenceButton2.BackColor = Color.FromName(colorSequence[1].ToString());
            SequenceButton3.BackColor = Color.FromName(colorSequence[2].ToString());
            SequenceButton4.BackColor = Color.FromName(colorSequence[3].ToString());
        }

        private void updateResultButtons(eValidColors[] i_GuessColors, out bool o_WonGame)
        {
            // Evaluate the guess
            Sequence guessSequence = new Sequence(i_GuessColors);
            SequenceComparison result = m_Logic.UpdateResultOfSequence(guessSequence);
            // Show result colors: Black = correct place, Yellow = correct color
            int numberOfBtnResult;

            for (numberOfBtnResult = 0; numberOfBtnResult < result.m_RightPositionAndColor; numberOfBtnResult++)
            {
                m_ResultButtons[m_CurrentGuess, numberOfBtnResult].BackColor = Color.Black;
            }

            for (int j = 0; j < result.m_NotInTheRightPosition; j++)
            {
                m_ResultButtons[m_CurrentGuess, j + numberOfBtnResult].BackColor = Color.Yellow;
            }

            o_WonGame = (result.m_RightPositionAndColor == GameLogic.k_LengthOfSequence);
        }
    }
}