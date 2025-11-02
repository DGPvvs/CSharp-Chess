namespace ChessLogic.Game
{
	using ChessLogic.Moves;
	using ChessLogic.Pieces;
	using Commons.Enums;
	using System;

	public class GameState
	{
		private readonly Board board;
		private readonly Dictionary<string, int> stateHistory;

		private PlayersTurns currentPlayer;
		private Result? result;
		private int noCaptureOrPawnMoves;
		private string stateString;

		public GameState(PlayersTurns player, Board board)
		{
			this.CurrentPlayer = player;
			this.Board = board;
			this.Result = null;
			this.noCaptureOrPawnMoves = 0;
			
			this.stateHistory = new Dictionary<string, int>();

			this.UpdateStateString();			
		}		

		public Board Board
		{
			get => board;
			private init => board = value;
		}

		public PlayersTurns CurrentPlayer
		{
			get => currentPlayer;
			private set => currentPlayer = value;
		}

		public Result Result
		{
			get => result;
			private set => result = value;
		}

		public IEnumerable<Move> LegalMovesForPiece(Position pos)
		{
			if (this.Board.IsEmpty(pos) || this.Board[pos].Color !=this.CurrentPlayer)
			{
				return Enumerable.Empty<Move>();
			}

			Piece piece = this.Board[pos];

			IEnumerable<Move> moveCandidats = piece.GetMoves(pos, this.Board);

			return moveCandidats.Where(move => move.IsLegal(this.Board));
		}

		public void MakeMove(Move move)
		{
			this.Board.SetPawnSkipPosition(this.CurrentPlayer, null);

			if (move.Execute(this.Board))
			{
				this.noCaptureOrPawnMoves = 0;
				this.stateHistory.Clear();
			}
			else
			{
				this.noCaptureOrPawnMoves++;
			}

			this.CurrentPlayer = this.CurrentPlayer.Opponent();
			this.UpdateStateString();
			this.CheckForGameOver();
		}

		public IEnumerable<Move> AllLegalMovesFor(PlayersTurns player) => this.Board.PiecePositionsFor(player).SelectMany(pos =>
			{
				return this.Board[pos].GetMoves(pos, this.Board);
			})
			.Where(move => move.IsLegal(this.Board));

		public bool IsGameOver() => this.Result != null;

		private void CheckForGameOver()
		{
			if (!this.AllLegalMovesFor(this.CurrentPlayer).Any())
			{
				if (this.Board.IsInCheck(this.CurrentPlayer))
				{
					this.Result = Result.Win(this.CurrentPlayer.Opponent());
				}
				else
				{
					this.Result = Result.Draw(EndReason.Stalemate);
				}
			}
			else if (this.Board.InsufficientMaterial())
			{
				this.Result = Result.Draw(EndReason.InsufficientMaterial);
			}
			else if (FiftyMoveRule())
			{
				this.Result = Result.Draw(EndReason.FiftyMoveRule);
			}
			else if (this.ThreefoldRepetition())
			{
				this.Result = Result.Draw(EndReason.ThreefoldRepetition);
			}
		}

		private bool FiftyMoveRule() => this.noCaptureOrPawnMoves >= 100;

		private void UpdateStateString()
		{
			this.stateString = new StateString(this.CurrentPlayer, this.Board).ToString();

			if (!this.stateHistory.ContainsKey(this.stateString))
			{
				this.stateHistory.Add(this.stateString, 0);
			}

			this.stateHistory[this.stateString]++;
		}

		private bool ThreefoldRepetition() => this.stateHistory[this.stateString] >= 3;
	}
}
