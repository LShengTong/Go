using System;
using System.Threading.Tasks;
using UnityEngine;

public sealed class KataGoPlayer : MonoBehaviour
{
    [SerializeField] private GoGame game;
    [SerializeField] private string directory = @"E:\Software\katago";
    [SerializeField] private string model = "kata1-tf3-b11c768-s12652M-d6659M.bin.gz";

    private enum Operation { Initialize, Play, Generate }
    private Operation operation;
    private Task<string> pending;
    private KataGoEngine engine;
    private int syncedMoves;
    private double startedAt;
    private StoneColor Color => game.PlayerColor == StoneColor.Black ? StoneColor.White : StoneColor.Black;

    private void OnEnable()
    {
        try
        {
            syncedMoves = 0;
            engine = new KataGoEngine(directory, model);
            Begin(Operation.Initialize, engine.Initialize());
        }
        catch (Exception error) { Fail(error); }
    }

    private void Begin(Operation next, Task<string> task)
    {
        operation = next;
        pending = task;
        startedAt = Time.realtimeSinceStartupAsDouble;
    }

    private void Update()
    {
        try
        {
            if (pending != null)
            {
                if (!pending.IsCompleted)
                {
                    if (Time.realtimeSinceStartupAsDouble - startedAt > (operation == Operation.Initialize ? 900 : 60))
                        throw new TimeoutException($"KataGo {operation} timed out.");
                    return;
                }
                string reply = pending.GetAwaiter().GetResult();
                pending = null;
                if (operation == Operation.Play) syncedMoves++;
                if (operation == Operation.Generate)
                {
                    ApplyReply(reply);
                    return;
                }
            }

            // Replay any moves made during startup or while this component was disabled.
            if (syncedMoves < game.History.Count)
            {
                var record = game.History[syncedMoves];
                string move = record.IsPass ? "pass" : KataGoEngine.Coordinate(record.Point.x, record.Point.y);
                Begin(Operation.Play, engine.Play(record.Color, move));
            }
            else if (game.CurrentPlayer == Color)
                Begin(Operation.Generate, engine.Generate(Color));
        }
        catch (Exception error) { Fail(error); }
    }

    private void ApplyReply(string reply)
    {
        if (game.History.Count != syncedMoves || game.CurrentPlayer != Color)
        {
            // An external move superseded the search. Restart and replay the actual game.
            enabled = false;
            enabled = true;
            return;
        }

        bool accepted;
        if (string.Equals(reply, "pass", StringComparison.OrdinalIgnoreCase))
            accepted = game.TryPass(Color);
        else
        {
            var point = KataGoEngine.Parse(reply);
            accepted = game.TryPlay(point.x, point.y, Color);
        }
        if (!accepted) throw new InvalidOperationException($"KataGo move rejected: {reply}");
        // genmove has already played this stone in KataGo.
        syncedMoves++;
    }

    private void Fail(Exception error)
    {
        Debug.LogError($"KataGo: {error.Message}", this);
        enabled = false;
    }

    private void OnDisable()
    {
        pending = null;
        engine?.Dispose();
        engine = null;
    }
}
