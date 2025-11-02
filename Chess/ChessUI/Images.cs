namespace ChessUI
{
	using ChessLogic.Pieces;
	using Commons.Enums;
	using System.Windows.Media;
	using System.Windows.Media.Imaging;

	using static Commons.GlobalConsts.GlobalConsts;

	public static class Images
	{
		private static readonly Dictionary<PieceType, ImageSource> whiteSources = new Dictionary<PieceType, ImageSource>()
		{
			{PieceType.Pawn, LoadImage(WhitePawn)},
			{PieceType.Rook, LoadImage(WhiteRook)},
			{PieceType.Knight, LoadImage(WhiteKnight)},
			{PieceType.Bishop, LoadImage(WhiteBishop)},
			{PieceType.Queen, LoadImage(WhiteQueen)},
			{PieceType.King, LoadImage(WhiteKing)},
		};

		private static readonly Dictionary<PieceType, ImageSource> blackSources = new Dictionary<PieceType, ImageSource>()
		{
			{PieceType.Pawn, LoadImage(BlackPawn)},
			{PieceType.Rook, LoadImage(BlackRook)},
			{PieceType.Knight, LoadImage(BlackKnight)},
			{PieceType.Bishop, LoadImage(BlackBishop)},
			{PieceType.Queen, LoadImage(BlackQueen)},
			{PieceType.King, LoadImage(BlackKing)},
		};

		private static ImageSource LoadImage(string filePath) => new BitmapImage(new Uri(filePath, UriKind.Relative));

		public static ImageSource GetImage(PlayersTurns color, PieceType type) => color == PlayersTurns.White ? whiteSources[type] : color == PlayersTurns.Black ? blackSources[type] : null;

		public static ImageSource GetImage(Piece piece) => piece == null ? null : GetImage(piece.Color, piece.Type);
	}
}
