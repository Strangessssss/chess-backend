using System.Security.Claims;
using Chess_beat.DtoS;
using Chess_beat.Services.Chess;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Chess_beat;

public class ChessBeatEndpointMapper
{
    public static void Map(IEndpointRouteBuilder builder)
    {
        builder.MapGet("/api/v1/board", GetBoardAsync);
        builder.MapPut("/api/v1/move", MoveAsync);
    }
    
    private static Task<Ok<BoardState>> GetBoardAsync(
        [FromServices] ChessGame game)
    {
        var moveResult = new BoardState(
            true, 
            game.GetFen(), 
            game.IsBlackKingChecked(), 
            game.IsWhiteKingChecked(), 
            game.IsEndGame(), 
            game.GetTurn(), 
            game.GetPossibleMoves());
        
        return Task.FromResult(TypedResults.Ok(moveResult));
    }
    
    private static Task<Ok<BoardState>> MoveAsync(
        [FromServices] ChessGame game,
        [FromBody] MoveDto request
        )
    {
        var moveResult = new BoardState(game.Move(new MoveDto(request.From, request.To)), game.GetFen(), 
            game.IsBlackKingChecked(), 
            game.IsWhiteKingChecked(), 
            game.IsEndGame(), 
            game.GetTurn(), 
            game.GetPossibleMoves());
        
        return Task.FromResult(TypedResults.Ok(moveResult));
    }
}