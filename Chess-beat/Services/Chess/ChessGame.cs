using System.Diagnostics;
using Chess_beat.DtoS;
using Chess_beat.Services.Chess;
using Chess;

namespace Chess_beat.Services.Chess;

public class ChessGame //: IDisposable
{
    // private readonly Process _stockfishProcess;
    private readonly ChessBoard _board = new();
    
    // public ChessGame(string stockfishPath)
    // {
    //     _stockfishProcess = new Process
    //     {
    //         StartInfo = new ProcessStartInfo
    //         {
    //             FileName = stockfishPath,
    //             RedirectStandardInput = true,
    //             RedirectStandardOutput = true,
    //             UseShellExecute = false,
    //             CreateNoWindow = true
    //         }
    //     };
    //     _stockfishProcess.Start();
    // }

    // public string GetFen()
    // {
    //     _stockfishProcess.StandardInput.WriteLine("d");
    //     _stockfishProcess.StandardInput.Flush();
    //
    //     while (_stockfishProcess.StandardOutput.ReadLine() is { } line)
    //     {
    //         if (line.StartsWith("Fen:"))
    //         {
    //             return line[5..].Trim();
    //         }
    //     }
    //     
    //     throw new Exception("Fen not found");
    // }
    
    // public string GetBestMove(List<string> moves)
    // {
    //     var movesString = string.Join(" ", moves);
    //
    //     _stockfishProcess.StandardInput.WriteLine(
    //         $"position startpos moves {movesString}"
    //     );
    //
    //     _stockfishProcess.StandardInput.WriteLine("go depth 20");
    //     _stockfishProcess.StandardInput.Flush();
    //
    //     while (true)
    //     {
    //         var line = _stockfishProcess.StandardOutput.ReadLine();
    //
    //         if (line == null)
    //             throw new Exception("Fen not found");
    //
    //         if (line.StartsWith("bestmove"))
    //         {
    //             return line.Split(' ')[1];
    //         }
    //     }
    // }
    
    // public void SetFen(string fen)
    // {
    //     _stockfishProcess.StandardInput.WriteLine($"position fen {fen}");
    // }
    
    // public void Reset()
    // {
    //     _stockfishProcess.StandardInput.WriteLine("position startpos");
    // }
    
    public bool Move(MoveDto move)
    {
        return _board.Move(new Move(move.From, move.To));
    }
    
    public List<MoveDto> GetPossibleMoves()
    {
        return _board.Moves().Select(m => new MoveDto(m.OriginalPosition.ToString(), m.NewPosition.ToString(), m.CapturedPiece?.ToString())).ToList();
    }

    public string GetFen()
    {
        return _board.ToFen();
    }
    
    public bool IsWhiteKingChecked()
    {
        return _board.WhiteKingChecked;
    }
    
    public bool IsBlackKingChecked()
    {
        return _board.BlackKingChecked;
    }
    
    public bool IsEndGame()
    {
        return _board.IsEndGame;
    }
    
    public string GetTurn()
    {
        return _board.Turn.ToString();
    }
    
    

    // public string GetBestMove()
    // {
    //     _stockfishProcess.StandardInput.WriteLine("go depth 20");
    //
    //     string? line;
    //     while ((line = _stockfishProcess.StandardOutput.ReadLine()) != null)
    //     {
    //         if (line.StartsWith("bestmove"))
    //         {
    //             return line.Split(' ')[1];
    //         }
    //     }
    //
    //     throw new Exception("Could not get best move from Stockfish");
    // }

    // public void Dispose()
    // {
    //     _stockfishProcess.Kill();
    //     _stockfishProcess.Dispose();
    // }
}