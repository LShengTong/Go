using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

internal sealed class KataGoEngine : IDisposable
{
    private const string Columns = "ABCDEFGHJKLMNOPQRST";
    private readonly Process process;
    private string lastError;

    internal KataGoEngine(string directory, string model)
    {
        var info = new ProcessStartInfo
        {
            WorkingDirectory = directory,
            FileName = Path.Combine(directory, "katago.exe"),
            Arguments = "gtp -config default_gtp.cfg -model \"" + model + "\"" +
                " -override-config rules=chinese,maxTime=5,maxVisits=1000000," +
                "allowResignation=false,ponderingEnabled=false,searchFactorWhenWinning=1," +
                "numSearchThreads=1,nnMaxBatchSize=1",
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            StandardInputEncoding = new UTF8Encoding(false)
        };
        process = Process.Start(info);
        process.ErrorDataReceived += (_, e) =>
        {
            if (!string.IsNullOrEmpty(e.Data)) lastError = e.Data;
        };
        process.BeginErrorReadLine();
    }

    internal Task<string> Initialize() => Task.Run(() =>
    {
        Command("boardsize 19");
        Command("clear_board");
        return Command("komi 7.5");
    });

    internal Task<string> Play(StoneColor color, string move) =>
        Task.Run(() => Command($"play {Side(color)} {move}"));

    internal Task<string> Generate(StoneColor color) =>
        Task.Run(() => Command($"genmove {Side(color)}"));

    private static string Side(StoneColor color) => color == StoneColor.Black ? "B" : "W";

    internal static string Coordinate(int x, int y) => $"{Columns[x]}{y + 1}";

    internal static Vector2Int Parse(string move)
    {
        int x = move.Length > 0 ? Columns.IndexOf(char.ToUpperInvariant(move[0])) : -1;
        if (x < 0 || !int.TryParse(move.Substring(1), out int row) || row < 1 || row > 19)
            throw new InvalidDataException($"Invalid KataGo move: {move}");
        return new(x, row - 1);
    }

    // The caller waits for each response before issuing the next command.
    private string Command(string command)
    {
        process.StandardInput.WriteLine(command);
        process.StandardInput.Flush();
        string reply = process.StandardOutput.ReadLine();
        if (reply == null) throw new EndOfStreamException($"KataGo stopped: {lastError}");
        if (!reply.StartsWith("=")) throw new InvalidDataException($"{command}: {reply}");
        while (true)
        {
            string line = process.StandardOutput.ReadLine();
            if (line == null) throw new EndOfStreamException(lastError);
            if (line.Length == 0) return reply.Substring(1).Trim();
        }
    }

    public void Dispose()
    {
        try
        {
            if (!process.HasExited) process.Kill();
        }
        catch (InvalidOperationException) { }
        finally { process.Dispose(); }
    }
}
