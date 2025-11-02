namespace ChessLogic.Game
{
	using Commons.Enums;
	using System.Runtime.CompilerServices;

	public class Counting
	{
		private readonly Dictionary<PieceType, int> whiteCount;
		private readonly Dictionary<PieceType, int> blackCount;

		private int tottalCount;

		public Counting()
		{
			this.whiteCount = new Dictionary<PieceType, int>();
			this.blackCount = new Dictionary<PieceType, int>();	
			
			foreach (PieceType pieceType in Enum.GetValues(typeof(PieceType)))
			{
				if (pieceType != PieceType.None)
				{
					this.whiteCount[pieceType] = 0;
					this.blackCount[pieceType] = 0;
				}
			}
		}

		public int TottalCount
		{
			get => tottalCount;
			private set => tottalCount = value;
		}

		public void Increment(PlayersTurns color, PieceType type)
		{
			if (type != PieceType.None)
			{
				if (color == PlayersTurns.White)
				{
					this.whiteCount[type]++;
				}
				else if (color == PlayersTurns.Black)
				{
					this.blackCount[type]++;
				}

				if (color != PlayersTurns.None)
				{
					this.tottalCount++;
				}
			}
		}

		public int White(PieceType type) => this.GetCount(PlayersTurns.White, type);

		public int Black(PieceType type) => this.GetCount(PlayersTurns.Black, type);

		private int GetCount(PlayersTurns color, PieceType type)
		{
			if (type == PieceType.None)
			{
				return 0;
			}
			return color switch
			{
				PlayersTurns.White => this.whiteCount[type],
				PlayersTurns.Black => this.blackCount[type],
				_ => 0,
			};
		}
	}
}
