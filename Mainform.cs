namespace SENG160_HighLow
{
    public partial class Mainform : Form
    {
		private Random rand = new Random();

		private int targetNumber;

		public Mainform()
        {
            InitializeComponent();

			LblInfo.Text = "Guess a number between 1 and 1000";

			ResetGame();
		}

		private void ResetGame()
		{
			targetNumber = rand.Next(1, 1001);
		}

		private void BtnSubmit_Click(object sender, EventArgs e)
		{
			int answer = (int) numericUpDown1.Value;

			if(answer < targetNumber)
			{
				LblInfo.Text = "Too Low! Try again.";
			}
			else if(answer > targetNumber)
			{
				LblInfo.Text = "Too High! Try again.";
			}
			else
			{
				LblInfo.Text = $"Correct! The number is {targetNumber}, Starting a new game.";
				ResetGame();
			}	
		}
	}
}
