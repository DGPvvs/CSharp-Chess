namespace ChessUI
{
	using ChessLogic.Game;
	using ChessUI.Enums;
	using Commons.Enums;
	using System;
	using System.Windows;
	using System.Windows.Controls;

	/// <summary>
	/// Interaction logic for GameOverMenu.xaml
	/// </summary>
	public partial class GameOverMenu : UserControl
	{
		public event Action<Option> OptionSelected;

		public GameOverMenu(GameState gameState)
		{
			this.InitializeComponent();

			Result result = gameState.Result;
			this.WinnerText.Text = GameOverMenu.GetWinnerText((PlayersTurns)result.Winner!);
			this.ReasonText.Text = GameOverMenu.GetReasonText(result.EndReason, gameState.CurrentPlayer);
		}

		private static string GetWinnerText(PlayersTurns player) => player == PlayersTurns.White ? "WHITE WINS!" : player == PlayersTurns.Black ? "BLACK WINS!" : "IT'S A DRAW!";

		//private static string GetWinnerText(PlayersTurns player) => player switch
		//{
		//	PlayersTurns.White => "White Wins!",
		//	PlayersTurns.Black => "Black Wins!",
		//	_ => "It's a Draw!"
		//};

		private static string PlayerString(PlayersTurns player) => player == PlayersTurns.White ? "WHITE" : player == PlayersTurns.Black ? "BLACK" : string.Empty;

		private static string GetReasonText(EndReason reason, PlayersTurns player) => reason switch
		{
			EndReason.Stalemate => $"STALEMATE - {GameOverMenu.PlayerString(player)} CAN`T MOVE",
			EndReason.Checkmate => $"CHECKMATE - {GameOverMenu.PlayerString(player)} CAN`T MOVE",
			EndReason.FiftyMoveRule => "FIFTY-MOVE RULE",
			EndReason.InsufficientMaterial => "INSUFFICIENT MATERIAL",
			EndReason.ThreefoldRepetition => "THREEFOLD REPETITION",
			_ => string.Empty,
		};

		private void Restart_Click(object sender, RoutedEventArgs e)
		{
			this.OptionSelected?.Invoke(Option.Restart);
		}

		private void Exit_Click(object sender, RoutedEventArgs e)
		{
			this.OptionSelected?.Invoke(Option.Exit);
		}
	}
}
