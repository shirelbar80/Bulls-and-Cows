using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MastermindGUIUI
{
    public partial class ColorSelection : Form
    {
        private MastermindGUILogic.eValidColors m_SelectedColor;

        public MastermindGUILogic.eValidColors SelectedColor
        {
            get { return m_SelectedColor; }
        }

        public ColorSelection()
        {
            InitializeComponent();
        }

        private void purpleColor_Click(object sender, EventArgs e)
        {
            m_SelectedColor = MastermindGUILogic.eValidColors.BlueViolet;
            Close();
        }

        private void redColor_Click(object sender, EventArgs e)
        {
            m_SelectedColor = MastermindGUILogic.eValidColors.IndianRed;
            Close();
        }

        private void greenColor_Click(object sender, EventArgs e)
        {
            m_SelectedColor = MastermindGUILogic.eValidColors.LightGreen;
            Close();
        }

        private void lightBlueColor_Click(object sender, EventArgs e)
        {
            m_SelectedColor = MastermindGUILogic.eValidColors.LightSkyBlue;
            Close();
        }

        private void whiteColor_Click(object sender, EventArgs e)
        {
            m_SelectedColor = MastermindGUILogic.eValidColors.White;
            Close();
        }

        private void brownColor_Click(object sender, EventArgs e)
        {
            m_SelectedColor = MastermindGUILogic.eValidColors.SaddleBrown;
            Close();
        }

        private void yellowColor_Click(object sender, EventArgs e)
        {
            m_SelectedColor = MastermindGUILogic.eValidColors.Yellow;
            Close();
        }

        private void blueColor_Click(object sender, EventArgs e)
        {
            m_SelectedColor = MastermindGUILogic.eValidColors.RoyalBlue;
            Close();
        }
    }
}