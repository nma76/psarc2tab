using Psarc2Tab.Application;
using Psarc2Tab.Domain;

namespace Psarc2Tab.Application.Tests;

/// <summary>Verifies the first-pass difficulty estimate and its unavailable boundary.</summary>
public sealed class DifficultyScoreCalculatorTests
{
    /// <summary>Returns a stable bounded score and measurements for repeated calculations.</summary>
    [Fact]
    public void Calculate_RepeatedSong_ReturnsDeterministicBoundedEstimate()
    {
        var song = new Song("Test", "Artist", [new Track("Lead", new GuitarTuning([40, 45, 50, 55, 59, 64]),
            [new NoteEvent(TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(0.25), new StringNumber(1), new FretNumber(2), NoteTechnique.Bend),
             new NoteEvent(TimeSpan.FromSeconds(2), TimeSpan.FromSeconds(0.25), new StringNumber(3), new FretNumber(10))],
            [new ChordEvent(TimeSpan.FromSeconds(3), TimeSpan.FromSeconds(0.5),
                [new FrettedNote(new StringNumber(1), new FretNumber(2)),
                 new FrettedNote(new StringNumber(2), new FretNumber(2)),
                 new FrettedNote(new StringNumber(3), new FretNumber(4))])])]);

        var first = ArrangementStatisticsCalculator.Calculate(song).Difficulty;
        var second = ArrangementStatisticsCalculator.Calculate(song).Difficulty;

        Assert.Equal(first, second);
        Assert.InRange(first.Score!.Value, 0, 100);
        Assert.Equal("low", first.Confidence);
        Assert.Equal(3, first.AverageChordTones);
        Assert.Equal(8, first.FretRange);
        Assert.True(first.AverageMovement > 0);
    }

    /// <summary>Leaves the estimate unavailable when the arrangement contains no note events.</summary>
    [Fact]
    public void Calculate_EmptyArrangement_HasNoScore()
    {
        var song = new Song("Test", "Artist", [new Track("Lead", new GuitarTuning([40]), [], [])]);

        var difficulty = ArrangementStatisticsCalculator.Calculate(song).Difficulty;

        Assert.Null(difficulty.Score);
        Assert.Equal("unavailable", difficulty.Confidence);
    }
}
