namespace ChessLogic
{
	using Commons.Enums;
	using System;
	using System.Collections.Generic;

	public class Position
	{
		private int row;
		private int column;

		public Position(int row, int column)
		{
			this.row = row;
			this.column = column;
		}

		public int Row
		{
			get => row;			
		}

		public int Column
		{
			get => column;
		}

		public override bool Equals(object obj) => obj is Position position &&
												   this.Row == position.Row &&
												   this.Column == position.Column;

		public override int GetHashCode() => HashCode.Combine(this.Row, this.Column);

		public PlayersTurns SquareColor() => ((row + column) & 1) == 0 ? PlayersTurns.White : PlayersTurns.Black;

		public static bool operator ==(Position left, Position right) => EqualityComparer<Position>.Default.Equals(left, right);

		public static bool operator !=(Position left, Position right) => !(left == right);

		public static Position operator +(Position pos, Direction dir) => new Position(pos.Row + dir.RowDelta, pos.Column + dir.ColumnDelta);

		public static Position operator +(Position pos1, Position pos2) => new Position(pos1.Row - pos2.Row, pos1.Column - pos2.Column);
	}
}
