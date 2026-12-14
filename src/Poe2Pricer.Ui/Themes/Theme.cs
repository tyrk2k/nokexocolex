using System.Windows.Media;

namespace Poe2Pricer.Ui;

// Colours of the program window. The only source of the colour values: Palette lays them into
// the resources as brushes, Themes/Theme.xaml names them from there.
// Colour has a meaning, it is no decoration: brass (Accent) for what is
// active, the main action, the focus and links, and for a hint that is no fault (the text-size
// line above the foot, issue #1); red (Warning) for a warning or an error; green
// (Ok) for "loaded" and "saved" in the status line; everything else in the neutral colours.
public sealed record Theme(
    Color Back,
    Color Panel,
    Color Field,
    Color TabIdle,
    Color Hover,
    Color Line,
    Color LineLight,
    Color Text,
    Color Muted,
    Color Accent,
    Color AccentHover,
    Color AccentDark,
    Color OnAccent,
    Color Chip,
    Color Warning,
    Color Ok
)
{
    private static Color C(string hex) => (Color)ColorConverter.ConvertFromString(hex);

    // Personal design system, revision 2026-12-02.
    // OnAccent is the dark text on brass. Chip is the dark ground of a rating (here the colour
    // of the fields), Warning the name of a rumour the source warns of.
    public static readonly Theme BlackGold = new(
        Back: C("#0B0B0C"), Panel: C("#141416"), Field: C("#1D1D20"), TabIdle: C("#141416"), Hover: C("#302718"),
        Line: C("#343438"), LineLight: C("#525055"), Text: C("#F0EEE8"), Muted: C("#B5B2AA"),
        Accent: C("#D6A541"), AccentHover: C("#E6B957"), AccentDark: C("#8A7036"), OnAccent: C("#17191C"),
        Chip: C("#1D1D20"), Warning: C("#F28B82"),
        // The dot of the status line, as in the mock-up.
        Ok: C("#A4CCA0"));

    public static Theme Current { get; } = BlackGold;

    public static string Hex(Color c) => $"#{c.R:X2}{c.G:X2}{c.B:X2}";
}
