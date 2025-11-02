namespace ChessLogic.Pieces
{
	using ChessLogic.Moves;
	using Commons.Enums;
	using System.Collections.Generic;

	public class Knight : Piece
	{
		private static readonly IEnumerable<Position> knightMoves = new Position[]
		{
			new Position(2, 1),
			new Position(1, 2),
			new Position(-1, 2),
			new Position(-2, 1),
			new Position(-2, -1),
			new Position(-1, -2),
			new Position(1, -2),
			new Position(2, -1)
		};

		public Knight(PlayersTurns color) : base(PieceType.Knight, color)
		{			
		}

		public override Piece Copy() => new Knight(this.Color)
										{
											HasMoved = this.HasMoved
										};

		public override IEnumerable<Move> GetMoves(Position from, Board board) =>this.MovePositions(from, board).Select(to => new NormalMove(from, to));

		private static IEnumerable<Position> PotentialToPositions(Position from)
		{
			foreach (Direction vDir in new Direction[] { Direction.North, Direction.South })
			{
				foreach (Direction hDir in new Direction[] { Direction.East, Direction.West })
				{
					yield return from + vDir + vDir + hDir;
					yield return from + vDir + hDir + hDir;
				}
			}
		}

		private IEnumerable<Position> MovePositions(Position from, Board board)
		{
			foreach (var move in Knight.knightMoves)
			{
				Position to = from + move;
				if (Board.IsInside(to) && (board.IsEmpty(to) || board[to].Color != this.Color))
				{
					yield return to;
					//yield return new NormalMove(from, to);
				}
			}

			//return PotentialToPositions(from).Where(pos => Board.IsInside(pos) && (board.IsEmpty(pos) || board[pos].Color != this.Color));
		}
	}
}
