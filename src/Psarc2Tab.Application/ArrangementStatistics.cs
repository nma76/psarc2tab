using Psarc2Tab.Domain;

namespace Psarc2Tab.Application;

/// <summary>Contains arrangement counts and ranges calculated from imported song events.</summary>
/// <param name="NoteCount">The number of standalone note events.</param>
/// <param name="ChordCount">The number of chord events.</param>
/// <param name="SectionCount">The number of imported sections.</param>
/// <param name="BendCount">Standalone notes carrying a bend technique.</param>
/// <param name="SlideCount">Standalone notes carrying a slide technique.</param>
/// <param name="HammerOnCount">Standalone notes carrying a hammer-on technique.</param>
/// <param name="PullOffCount">Standalone notes carrying a pull-off technique.</param>
/// <param name="UsedStrings">Distinct string positions used by notes or chord tones.</param>
/// <param name="MinimumFret">The lowest fret used by notes or chord tones.</param>
/// <param name="MaximumFret">The highest fret used by notes or chord tones.</param>
/// <param name="Length">The latest event end, or onset when the event has no duration.</param>
/// <param name="Difficulty">A heuristic difficulty estimate and its evidence measurements.</param>
public sealed record ArrangementStatistics(int NoteCount, int ChordCount, int SectionCount,
    int BendCount, int SlideCount, int HammerOnCount, int PullOffCount, IReadOnlyList<int> UsedStrings,
    int? MinimumFret, int? MaximumFret, TimeSpan Length, DifficultyAssessment Difficulty);

/// <summary>Contains a heuristic difficulty estimate and the measurements behind it.</summary>
/// <param name="Score">The rounded estimate from 0 to 100, or null when no events exist.</param>
/// <param name="Confidence">A qualitative description of evidence quality.</param>
/// <param name="EventsPerMinute">The count of note and chord-tone events per minute.</param>
/// <param name="ChordShare">The fraction of events belonging to chords.</param>
/// <param name="AverageChordTones">The average number of tones in each chord.</param>
/// <param name="FretRange">The distance between minimum and maximum fret.</param>
/// <param name="AverageMovement">The average adjacent-event movement in fret and string position.</param>
/// <param name="TechniqueShare">The fraction of standalone notes with a modeled technique.</param>
public sealed record DifficultyAssessment(int? Score, string Confidence, double EventsPerMinute,
    double ChordShare, double AverageChordTones, int FretRange, double AverageMovement, double TechniqueShare);

/// <summary>Calculates deterministic statistics from an imported song.</summary>
public static class ArrangementStatisticsCalculator
{
    /// <summary>Calculates event counts, techniques, positions, and latest event time.</summary>
    /// <param name="song">The imported song containing one or more tracks.</param>
    /// <returns>Statistics derived only from events present in the song.</returns>
    public static ArrangementStatistics Calculate(Song song)
    {
        ArgumentNullException.ThrowIfNull(song);
        var notes = song.Tracks.SelectMany(track => track.Notes).ToArray();
        var chords = song.Tracks.SelectMany(track => track.Chords).ToArray();
        var chordNotes = chords.SelectMany(chord => chord.Notes).ToArray();
        var strings = notes.Select(note => note.StringNumber.Value)
            .Concat(chordNotes.Select(note => note.StringNumber.Value)).Distinct().Order().ToArray();
        var frets = notes.Select(note => note.FretNumber.Value)
            .Concat(chordNotes.Select(note => note.FretNumber.Value)).ToArray();
        var length = notes.Select(note => GetEventEnd(note.Position, note.Duration))
            .Concat(chords.Select(chord => GetEventEnd(chord.Position, chord.Duration)))
            .DefaultIfEmpty(TimeSpan.Zero).Max();

        int? minimumFret = frets.Length == 0 ? null : frets.Min();
        int? maximumFret = frets.Length == 0 ? null : frets.Max();
        var difficulty = DifficultyScoreCalculator.Calculate(song, length, minimumFret, maximumFret);
        return new ArrangementStatistics(notes.Length, chords.Length, song.Sections.Count,
            CountTechnique(notes, NoteTechnique.Bend), CountTechnique(notes, NoteTechnique.Slide),
            CountTechnique(notes, NoteTechnique.HammerOn), CountTechnique(notes, NoteTechnique.PullOff),
            Array.AsReadOnly(strings), minimumFret, maximumFret, length, difficulty);
    }

    /// <summary>Counts note events carrying a requested technique flag.</summary>
    /// <param name="notes">The standalone note events.</param>
    /// <param name="technique">The technique to count.</param>
    /// <returns>The number of matching events.</returns>
    private static int CountTechnique(IEnumerable<NoteEvent> notes, NoteTechnique technique) =>
        notes.Count(note => (note.Techniques & technique) != 0);

    /// <summary>Calculates an event end without overflowing the representable timeline.</summary>
    /// <param name="position">The event start.</param>
    /// <param name="duration">The event duration.</param>
    /// <returns>The end time, saturated at the largest supported timeline value.</returns>
    private static TimeSpan GetEventEnd(TimeSpan position, TimeSpan duration) =>
        duration > TimeSpan.MaxValue - position ? TimeSpan.MaxValue : position + duration;
}

/// <summary>Calculates an explainable, deterministic first-pass arrangement difficulty estimate.</summary>
public static class DifficultyScoreCalculator
{
    /// <summary>Calculates a 0–100 heuristic score from imported arrangement events.</summary>
    /// <param name="song">The imported song containing one arrangement.</param>
    /// <param name="length">The latest event end in the arrangement.</param>
    /// <param name="minimumFret">The lowest event fret, or null when the arrangement is empty.</param>
    /// <param name="maximumFret">The highest event fret, or null when the arrangement is empty.</param>
    /// <returns>The estimated score and explanatory component measurements.</returns>
    public static DifficultyAssessment Calculate(Song song, TimeSpan length, int? minimumFret, int? maximumFret)
    {
        ArgumentNullException.ThrowIfNull(song);
        var notes = song.Tracks.SelectMany(track => track.Notes).ToArray();
        var chords = song.Tracks.SelectMany(track => track.Chords).ToArray();
        var chordTones = chords.Sum(chord => chord.Notes.Count);
        var eventCount = notes.Length + chordTones;
        if (eventCount == 0)
        {
            return new DifficultyAssessment(null, "unavailable", 0, 0, 0, 0, 0, 0);
        }

        var minutes = length.TotalMinutes;
        var eventsPerMinute = minutes <= 0 ? 0 : eventCount / minutes;
        var chordShare = chordTones / (double)eventCount;
        var averageChordTones = chords.Length == 0 ? 0 : chordTones / (double)chords.Length;
        var fretRange = minimumFret is { } minimum && maximumFret is { } maximum ? maximum - minimum : 0;
        var techniqueCount = notes.Count(note => note.Techniques != NoteTechnique.None);
        var techniqueShare = notes.Length == 0 ? 0 : techniqueCount / (double)notes.Length;
        var movement = CalculateAverageMovement(song);

        var score = 25 * Normalize(eventsPerMinute, 60)
            + 15 * Normalize(chordShare, 0.5)
            + 10 * Normalize(averageChordTones - 1, 5)
            + 15 * Normalize(fretRange, 24)
            + 20 * Normalize(movement, 8)
            + 15 * Normalize(techniqueShare, 0.6);
        return new DifficultyAssessment((int)Math.Round(score, MidpointRounding.AwayFromZero), "low",
            eventsPerMinute, chordShare, averageChordTones, fretRange, movement, techniqueShare);
    }

    /// <summary>Normalizes a nonnegative measurement to the inclusive zero-to-one range.</summary>
    /// <param name="value">The measurement to normalize.</param>
    /// <param name="maximum">The value that reaches the maximum contribution.</param>
    /// <returns>A value between zero and one.</returns>
    private static double Normalize(double value, double maximum) => Math.Clamp(value / maximum, 0, 1);

    /// <summary>Measures mean adjacent change in fret center and string center for timed events.</summary>
    /// <param name="song">The imported arrangement.</param>
    /// <returns>The mean movement across adjacent timed events.</returns>
    private static double CalculateAverageMovement(Song song)
    {
        var events = song.Tracks.SelectMany(track =>
            track.Notes.Select(note => (Position: note.Position, Fret: (double)note.FretNumber.Value, String: (double)note.StringNumber.Value))
            .Concat(track.Chords.Select(chord => (Position: chord.Position,
                Fret: chord.Notes.Average(note => (double)note.FretNumber.Value),
                String: chord.Notes.Average(note => (double)note.StringNumber.Value)))))
            .GroupBy(item => item.Position)
            .Select(group => (Position: group.Key, Fret: group.Average(item => item.Fret), String: group.Average(item => item.String)))
            .OrderBy(item => item.Position).ToArray();
        if (events.Length < 2)
        {
            return 0;
        }

        var total = 0d;
        for (var index = 1; index < events.Length; index++)
        {
            total += Math.Abs(events[index].Fret - events[index - 1].Fret)
                + Math.Abs(events[index].String - events[index - 1].String) / 2;
        }

        return total / (events.Length - 1);
    }
}
