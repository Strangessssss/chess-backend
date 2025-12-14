namespace Chess_beat.DtoS;

public record BoardState(bool IsValid, string Fen, bool BlackKingChecked, bool WhiteKingChecked, bool IsMate, string Turn, List<MoveDto> Moves);