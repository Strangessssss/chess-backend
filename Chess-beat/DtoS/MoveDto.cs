namespace Chess_beat.DtoS;

public record MoveDto(string From, string To, string? TargetPiece = null);