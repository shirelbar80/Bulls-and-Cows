using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MastermindGUILogic;

namespace MastermindGUIUI
{
    public class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles(); 
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new NumberOfGuessesSetup(new GameBoard(new GameLogic(), new ColorSelection())));
        }
    }
}