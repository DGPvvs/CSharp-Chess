namespace ChessUI
{
	using ChessLogic;
	using ChessLogic.Game;
	using ChessLogic.Moves;
	using ChessLogic.Pieces;
	using ChessUI.Cursors;
	using ChessUI.Enums;
	using Commons.Enums;
	using System;
	using System.Windows;
	using System.Windows.Controls;
	using System.Windows.Input;
	using System.Windows.Media;
	using System.Windows.Shapes;

	/// <summary>
	/// Interaction logic for MainWindow.xaml
	/// </summary>
	public partial class MainWindow : Window
	{
		private readonly Image[,] pieceImages;
		private readonly Rectangle [,] highLights;
		private readonly Dictionary<Position, Move> moveCache;

		private GameState gameState;
		private Position? selectedPosition;

		public MainWindow()
		{
			this.pieceImages = new Image[8, 8];
			this.highLights = new Rectangle[8, 8];
			this.moveCache = new Dictionary<Position, Move>();
			this.selectedPosition = null;

			this.InitializeComponent();
			this.InitializeBoard();

			this.gameState = new GameState(PlayersTurns.White, Board.Initial());
			this.DrawBoard(this.gameState.Board);
			this.Cursor = this.SetCursor(this.gameState.CurrentPlayer);
		}

		private void InitializeBoard()
		{
			for (int row = 0; row < 8; row++)
			{
				for (int col = 0; col < 8; col++)
				{
					Image image = new Image();
					
					this.pieceImages[row, col] = image;
					this.PieceGrid.Children.Add(image);

					Rectangle highLight = new Rectangle();
					this.highLights[row, col] = highLight;
					HighlightGrid.Children.Add(highLight);
				}
			}
		}

		private void DrawBoard(Board board)
		{
			for (int row = 0; row < 8; row++)
			{
				for (int col = 0; col < 8; col++)
				{
					Piece piece = board[row, col];
					this.pieceImages[row, col].Source = Images.GetImage(piece);
				}
			}
		}

		private void BoardGrid_MouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
		{
			if (this.IsMenuOnScreen())
			{
				return;
			}

			Position position = this.ToSquarePosition(e.GetPosition(BoardGrid));

			if (this.selectedPosition == null)
			{
				this.OnFromPositionSelected(position);				
			}
			else
			{
				this.OnToPositionSelected(position);				
			}
		}

		private void OnToPositionSelected(Position position)
		{
			this.selectedPosition = null;
			this.HideHighlights();

			if (this.moveCache.TryGetValue(position, out Move? move))
			{
				if (move.MoveType == MoveType.PawnPromotion)
				{
					this.HandlePromotion(move.FromPos, move.ToPos);
				}
				else
				{
					this.HandleMove(move);
				}				
			}			
		}

		private void HandlePromotion(Position from, Position to)
		{
			this.pieceImages[to.Row, to.Column].Source = Images.GetImage(this.gameState.CurrentPlayer, PieceType.Pawn);
			this.pieceImages[from.Row, from.Column].Source = null;

			PromotionMenu menu = new PromotionMenu(this.gameState.CurrentPlayer);
			this.MenuContainer.Content = menu;

			menu.PieceSelected += pieceType =>
			{
				this.MenuContainer.Content = null;
				Move promotionMove = new PawnPromotion(from, to, pieceType);
				this.HandleMove(promotionMove);
			};
		}

		private void HandleMove(Move move)
		{
			this.gameState.MakeMove(move);

			this.DrawBoard(this.gameState.Board);

			this.Cursor = this.SetCursor(this.gameState.CurrentPlayer);

			if (this.gameState.IsGameOver())
			{
				this.ShowGameOverMenu();
			}
		}

		private void OnFromPositionSelected(Position position)
		{
			IEnumerable<Move> moves = this.gameState.LegalMovesForPiece(position);

			if (moves.Any())
			{
				this.selectedPosition = position;
				this.CacheMoves(moves);
				this.ShowHighlights();
			}
		}

		private Position ToSquarePosition(Point point) => new Position((int)(point.Y / (BoardGrid.ActualHeight / 8)), (int)(point.X / (BoardGrid.ActualWidth / 8)));

		private void CacheMoves(IEnumerable<Move> moves)
		{
			this.moveCache.Clear();

			foreach (Move move in moves)
			{
				this.moveCache[move.ToPos] = move;
			}
		}

		private void ShowHighlights()
		{
			Color color = Color.FromArgb(150, 125, 255, 125);

			foreach (Position to in this.moveCache.Keys)
			{
				this.highLights[to.Row, to.Column].Fill = new SolidColorBrush(color);
			}
		}

		private void HideHighlights()
		{
			foreach (Position to in this.moveCache.Keys)
			{
				this.highLights[to.Row, to.Column].Fill = Brushes.Transparent;
			}
		}

		private Cursor SetCursor(PlayersTurns player) => (player == PlayersTurns.White) ? ChessCursors.WhiteCursor : ChessCursors.BlackCursor;

		private bool IsMenuOnScreen() => this.MenuContainer.Content != null;

		private void ShowGameOverMenu()
		{
			GameOverMenu menu = new GameOverMenu(this.gameState);
			this.MenuContainer.Content = menu;
			menu.OptionSelected  += option =>
			{
				if (option == Enums.Option.Restart)
				{
					this.MenuContainer.Content = null;
					this.RestartGame();
				}
				else
				{
					Application.Current.Shutdown();
				}
			};
		}

		private void RestartGame()
		{
			this.selectedPosition = null;
			this.HideHighlights();
			this.moveCache.Clear();

			this.gameState = new GameState(PlayersTurns.White, Board.Initial());
			this.DrawBoard(this.gameState.Board);
			this.Cursor =  this.SetCursor(this.gameState.CurrentPlayer);
		}

		private void Window_KeyDown(object sender, KeyEventArgs e)
		{
			if (!this.IsMenuOnScreen() && e.Key == Key.Escape)
			{
				this.ShowPauseMenu();
			}
		}

		private void ShowPauseMenu()
		{
			PauseMenu menu = new PauseMenu();
			this.MenuContainer.Content = menu;
			menu.OptionSelected += option =>
			{
				this.MenuContainer.Content = null;

				if (option == Option.Restart)
				{
					this.RestartGame();
				}
			};
		}
	}
}