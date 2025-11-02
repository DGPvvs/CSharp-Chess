namespace ChessLogic
{
	using Commons.Enums;

	public static class PlayerExtensions
	{
		public static PlayersTurns Opponent(this PlayersTurns player) => player == PlayersTurns.White ? PlayersTurns.Black : player == PlayersTurns.Black ? PlayersTurns.White : PlayersTurns.None;
	}
}
