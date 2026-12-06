# psarckit

[![CI](https://github.com/nma76/psarc2tab/actions/workflows/ci.yml/badge.svg?branch=develop)](https://github.com/nma76/psarc2tab/actions/workflows/ci.yml)
[![Release](https://github.com/nma76/psarc2tab/actions/workflows/release.yml/badge.svg)](https://github.com/nma76/psarc2tab/actions/workflows/release.yml)
[![Downloads](https://img.shields.io/github/downloads/nma76/psarc2tab/latest/total)](https://github.com/nma76/psarc2tab/releases/latest)

## One Rocksmith archive. Tabs, MIDI, Feedpak (beta), and more.

Turn supported Rocksmith PSARC archives into practice and analysis files.
Export Lead, Rhythm, and Bass arrangements as ASCII tabs, Standard MIDI, or
beta Feedpak packages; inspect fretboard patterns with heatmaps and review
archive or arrangement statistics. You can also export timed lyrics as LRC
files and batch-export tabs. Runs from the command line on Windows, macOS, and
Linux.

## See it in action

<table>
  <tr>
    <td width="50%"><strong>Fretboard heatmap</strong><br><img src="docs/images/heatmap-preview.svg" alt="Terminal preview of a generated fretboard heatmap for a Rocksmith Rhythm arrangement" width="100%"></td>
    <td width="50%"><strong>MIDI export</strong><br><img src="docs/images/midi-export.svg" alt="Terminal command and track overview for exporting Rocksmith arrangements to a Standard MIDI file" width="100%"></td>
  </tr>
  <tr>
    <td width="50%"><strong>Batch tab export</strong><br><img src="docs/images/batch-export.svg" alt="Batch command showing multiple PSARC archives becoming separate tab files" width="100%"></td>
    <td width="50%"><strong>Feedpak export (beta)</strong><br><img src="docs/images/feedpak-export.svg" alt="Terminal command exporting a Rocksmith archive into a beta FeedBack-compatible Feedpak package" width="100%"></td>
  </tr>
</table>

## Usage

Download a ready-to-run package from
[Releases](https://github.com/nma76/psarc2tab/releases/latest), or build from
source as described under [Development](#development).

```sh
# List arrangements, then export all supported instrument arrangements
psarckit --in song_p.psarc --list
psarckit --in song_p.psarc --out song.tab

# Export one arrangement, MIDI, lyrics, or a heatmap
psarckit --in song_p.psarc --out lead.tab --arr 1
psarckit --in song_p.psarc --out song.mid --format midi
psarckit --in song_p.psarc --out lyrics.lrc --arr 4
psarckit --in song_p.psarc --format heatmap

# Inspect archive and arrangement statistics; batch-export tabs
psarckit --in song_p.psarc --stats
psarckit --in archives --batch "*_p.psarc" --out tabs

# Export a beta Feedpak package (requires vgmstream-cli; see Requirements)
psarckit --in song_p.psarc --out song.feedpak --format feedpak
psarckit --help
```

By default, export includes every supported Lead, Rhythm, and Bass arrangement;
use `--arr <number>` to select one. `--arr all` is equivalent to omitting the
option. The numbered choices come from `--list`. Lyrics are exported by
selecting their listed number. Tab output uses the requested path as a base
name and adds instrument suffixes, for example `song-lead.tab` and
`song-bass.tab`. Existing files are never overwritten. Batch patterns match
filenames in the input directory only; `*` matches any sequence and `?` one
character. Batch export currently supports tabs only.

## Upgrade to 3.0

The product and executable are now named PsarcKit and `psarckit`. Update
scripts, launch configurations, and project references that use `psarc2tab` or
`Psarc2Tab`; there is no compatibility command or namespace alias. The
`PSARC2TAB_VGMSTREAM` setting has been renamed to `PSARCKIT_VGMSTREAM`. Archive
and export formats are unchanged by this rename.

Available formats are `tab`, `midi`, `heatmap`, and `feedpak`. Selecting a
Lyrics entry exports an LRC file. MIDI combines all selected arrangements into
one type-1 file; use `--drums` with `--format midi` to add an optional synthetic
beat. Heatmaps can be printed to the terminal or saved as text. `--stats`
reports archive details and per-arrangement note, technique, string, fret, and
estimated-difficulty statistics without creating an output file. It also shows
the mean difficulty score for the nonempty arrangements included in the report;
`--arr <number>` limits that score to the selected arrangement. The score is a
low-confidence heuristic, not a player skill rating; see Known limitations
below for its measurements and scales.

## Requirements

Released platform packages are self-contained and do not require a separate
.NET installation. Building from source requires the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0).

Only beta Feedpak export needs the external `vgmstream-cli` decoder, built with
Wwise Vorbis (`libvorbis`) support. Get platform builds from the
[official vgmstream releases](https://github.com/vgmstream/vgmstream-releases/releases).
The executable must be on `PATH`, or set `PSARCKIT_VGMSTREAM` to its full path.
For example, set the variable in the terminal before running psarckit:

```sh
# macOS / Linux
export PSARCKIT_VGMSTREAM="/path/to/vgmstream-cli"
```

```powershell
# Windows PowerShell
$env:PSARCKIT_VGMSTREAM = "C:\path\to\vgmstream-cli.exe"
```

If no suitable build is available, see the upstream
[build guide](https://github.com/vgmstream/vgmstream/blob/master/doc/BUILD.md).
The decoder is not bundled with psarckit. See its
[license notice](https://github.com/vgmstream/vgmstream/blob/master/COPYING)
and the terms for the specific build you install.

## Known limitations

- Support is based on observed PSARC layouts and tested PC examples. XML and
  SNG charts are supported; no SNG-based Mac archive has been verified.
- Imports select the full difficulty for each phrase iteration. Phrase
  structure, anchors, and hand shapes are not exported. Nonzero song offsets
  are rejected while their meaning is unverified.
- MIDI uses available beat and tempo data, or falls back to 120 BPM when there
  are too few beat markers. Note techniques are not encoded. Events without a
  duration ring until the next onset; this duration rule has not been compared
  with playback in Rocksmith or common MIDI players.
- Feedpak is beta and currently supports single-song archives with one or two
  WEM files. It does not include cover art or difficulty ladders; some technique
  details are not represented. Capo is taken from XML only and does not change
  fret positions.
- `--stats` reports an estimated difficulty score from 0 to 100 for each
  imported arrangement and the arithmetic mean for the arrangements shown.
  The first-pass score gives weight to event density (25%), chord share (15%),
  chord size (10%), fret span (15%), adjacent fret/string movement (20%), and
  the share of standalone notes with modeled techniques (15%). Density is
  events per minute using note events plus chord tones; component scales reach
  their maximum at 60 events/minute, 50% chord tones, five extra chord tones,
  24 frets of span, eight movement units, and 60% technique-bearing notes.
  Each component is clamped to its scale and the weighted sum is rounded to an
  integer. Overall difficulty is the unweighted mean of nonempty arrangement
  scores; with `--arr`, it covers only the selected arrangement. This is a
  provisional heuristic, not a player skill rating. Movement compares the mean
  fret and string positions of consecutive timed events, grouping events at
  the same timestamp; each string step counts as half a fret movement unit.
  Confidence is shown as `low` because the weights and thresholds have not
  been calibrated against player feedback. Timing gaps, actual bend/slide
  sizes, fingering, and difficulty-ladder transitions are not represented, so
  compare scores as a rough within-project signal rather than an objective
  measure.
- Heatmaps show counts by string and fret, not timing or recommended fingering.
- Lyrics use the observed `*_vocals` entry naming. Mac SNG lyric parsing has
  synthetic test coverage only.

For confirmed format observations and remaining questions, see
[Rocksmith format facts](docs/rocksmith-format-facts.md).
## Development

```sh
dotnet build PsarcKit.slnx
dotnet test PsarcKit.slnx
```

Pushes to `develop` run the Release build and full test suite. Stable semantic
version tags such as `v1.2.3` create self-contained packages for `win-x64`,
`osx-arm64`, `linux-x64`, and `linux-arm64`, attached to a GitHub Release with
SHA-256 checksums.
