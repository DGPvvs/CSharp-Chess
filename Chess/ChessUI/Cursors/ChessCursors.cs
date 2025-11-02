namespace ChessUI.Cursors
{
	using System.Windows;
	using System.Windows.Input;

	using static Commons.GlobalConsts.GlobalConsts;

	public static class ChessCursors
	{
		public static readonly Cursor WhiteCursor = ChessCursors.LoadCursor(WhiteCur);
		public static readonly Cursor BlackCursor = ChessCursors.LoadCursor(BlackCur);

		private static Cursor LoadCursor(string filePath) => new Cursor(Application.GetResourceStream(new Uri(filePath, UriKind.Relative)).Stream, true);
	}
}
