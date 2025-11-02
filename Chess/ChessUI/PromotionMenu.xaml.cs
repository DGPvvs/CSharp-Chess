namespace ChessUI
{
	using Commons.Enums;
	using System.Windows.Controls;

	/// <summary>
	/// Interaction logic for PromotionMenu.xaml
	/// </summary>
	public partial class PromotionMenu : UserControl
	{
		public event Action<PieceType> PieceSelected;

		public PromotionMenu(PlayersTurns player)
		{
			InitializeComponent();
			this.QueenImg.Source = Images.GetImage(player, PieceType.Queen);
			this.RookImg.Source = Images.GetImage(player, PieceType.Rook);
			this.BishopImg.Source = Images.GetImage(player, PieceType.Bishop);
			this.KnightImg.Source = Images.GetImage(player, PieceType.Knight);
		}

		private void RookImg_MouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
		{
			this.PieceSelected?.Invoke(PieceType.Rook);
		}

		private void KnightImg_MouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
		{
			this.PieceSelected?.Invoke(PieceType.Knight);
		}

		private void BishopImg_MouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
		{
			this.PieceSelected?.Invoke(PieceType.Bishop);
		}

		private void QueenImg_MouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
		{
			this.PieceSelected?.Invoke(PieceType.Queen);
		}
	}
}
