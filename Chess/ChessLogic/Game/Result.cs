namespace ChessLogic.Game
{
	using Commons.Enums;

	public class Result
	{
		private readonly PlayersTurns? winner;
		private readonly EndReason endReason;

		public Result(PlayersTurns? winner, EndReason endReason)
		{
			this.winner = winner;
			this.endReason = endReason;
		}

		public PlayersTurns? Winner
		{
			get => this.winner;
		}

		public EndReason EndReason
		{
			get => this.endReason;
		}

		public static Result Win(PlayersTurns? winner) => new Result(winner, EndReason.Checkmate);

		public static Result Draw(EndReason reason) => new Result(PlayersTurns.None, reason);
	}
}
