namespace ChessLogic.Game
{
	using ChessLogic.Pieces;
	using Commons.Enums;
	using System.Text;

	public class StateString
	{
		private readonly StringBuilder sb;

		public StateString()
		{
			this.sb = new StringBuilder();
		}

		public StateString(PlayersTurns player, Board board) : this()
		{
			this.AddPiecePlacement(board);
			this.sb.Append(' ');
			this.AddCurrentPlayer(player);
			this.sb.Append(' ');
			this.AddCastlingRights(board);
			this.sb.Append(' ');
			this.AddEnPassant(board, player);
		}

		public override string ToString() => this.sb.ToString();

		private static char PieceChar(Piece piece)
		{
			char c = piece.Type switch
			{
				PieceType.Pawn => 'p',
				PieceType.Rook => 'r',
				PieceType.Knight => 'n',
				PieceType.Bishop => 'b',
				PieceType.Queen => 'q',
				PieceType.King => 'k',
				_ => ' '
			};

			return piece.Color == PlayersTurns.White
				? char.ToUpper(c)
				: c;
		}

		private void AddRowData(Board board, byte row)
		{
			byte emptyCount = 0;

			for (byte col = 0; col < 8; col++)
			{
				Piece piece = board[row, col];

				if (piece == null)
				{
					emptyCount++;
				}
				else
				{
					if (emptyCount > 0)
					{
						this.sb.Append(emptyCount.ToString());
						emptyCount = 0;
					}

					this.sb.Append(StateString.PieceChar(piece).ToString());
				}
			}

			if (emptyCount > 0)
			{
				this.sb.Append(emptyCount.ToString());
			}
		}

		private void AddPiecePlacement(Board board)
		{
			for (byte row = 0; row < 8; row++)
			{
				if (row != 0)
				{
					this.sb.Append('/');
				}

				this.AddRowData(board, row);
			}
		}

		private void AddCurrentPlayer(PlayersTurns player)
		{
			this.sb.Append(
				player == PlayersTurns.White
				? 'w'
				: 'b'
				);
		}

		private void AddCastlingRights(Board board)
		{
			bool castleWKS = board.CastleRightKingside(PlayersTurns.White);
			bool castleWQS = board.CastleRightQueenside(PlayersTurns.White);

			bool castleBKS = board.CastleRightKingside(PlayersTurns.Black);
			bool castleBQS = board.CastleRightQueenside(PlayersTurns.Black);

			if (!castleWKS && !castleWQS && !castleBKS && !castleBQS)
			{
				this.sb.Append('-');
				return;
			}

			if (castleWKS)
			{
				this.sb.Append('K');
			}

			if (castleWQS)
			{
				this.sb.Append('Q');
			}

			if (castleBKS)
			{
				this.sb.Append('k');
			}

			if (castleBQS)
			{
				this.sb.Append('q');
			}
		}

		private void AddEnPassant(Board board, PlayersTurns currentPlayer)
		{
			if (!board.CancaptureEnPassant(currentPlayer))
			{
				this.sb.Append('-');
				return;
			}

			Position? pos = board.GetPawnSkipPosition(currentPlayer.Opponent());

			char file = (char)('a' + pos.Column);
			byte rank = (byte)(8 - pos.Row);

			this.sb.Append(file.ToString());
			this.sb.Append(rank.ToString());
		}
	}
}
