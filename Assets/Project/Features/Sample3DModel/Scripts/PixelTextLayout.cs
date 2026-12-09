using System;
using System.Collections.Generic;
using System.Text;

//Lays out a text in the PixelFont and picks the line breaks that give the biggest cubes in the available space.
public static class PixelTextLayout
{
    private const char LINE_BREAK = '\n';
    private const char WORD_BREAK = ' ';

    private static readonly char[] WORD_SEPARATORS = { ' ', '\t', '\r' };

    private const int MAX_UNBROKEN_WORD_LENGTH = 12;

    public static PixelTextFit Fit(string text, bool wrap, float width, float height, int depthInCubes)
    {
        List<string> paragraphs = Paragraphs(text ?? "");
        if (paragraphs.Count == 0)
        {
            return PixelTextFit.Empty;
        }

        List<string> bestLines = paragraphs;
        float bestCellSize = CellSize(paragraphs, width, height, depthInCubes);

        if (wrap)
        {
            for (int limit = MaxLineWidth(paragraphs) - 1; limit >= WidestGlyph(paragraphs); limit--)
            {
                List<string> lines = Wrap(paragraphs, limit);
                float cellSize = CellSize(lines, width, height, depthInCubes);
                if (cellSize > bestCellSize)
                {
                    bestCellSize = cellSize;
                    bestLines = lines;
                }
            }
        }

        return new PixelTextFit(BuildGrid(bestLines), bestCellSize);
    }

    private static float CellSize(List<string> lines, float width, float height, int depthInCubes)
    {
        int columns = MaxLineWidth(lines);
        int rows = Rows(lines);

        float byWidth = width / MathF.Sqrt(columns * columns + depthInCubes * depthInCubes);
        float byHeight = height / rows;
        return MathF.Min(byWidth, byHeight);
    }

    private static List<string> Paragraphs(string text)
    {
        List<string> paragraphs = new List<string>();
        foreach (string line in OneGlyphPerCharacter(text).Split(LINE_BREAK))
        {
            string[] words = line.Split(WORD_SEPARATORS, StringSplitOptions.RemoveEmptyEntries);
            if (words.Length > 0)
            {
                paragraphs.Add(string.Join(WORD_BREAK.ToString(), words));
            }
        }
        return paragraphs;
    }

    private static string OneGlyphPerCharacter(string text)
    {
        StringBuilder result = new StringBuilder(text.Length);
        foreach (char character in text)
        {
            if (char.IsLowSurrogate(character))
            {
                continue;
            }
            result.Append(char.IsHighSurrogate(character) ? PixelFont.FALLBACK : character);
        }
        return result.ToString();
    }

    private static List<string> Wrap(List<string> paragraphs, int limit)
    {
        List<string> lines = new List<string>();
        foreach (string paragraph in paragraphs)
        {
            string line = "";
            foreach (string word in paragraph.Split(WORD_BREAK))
            {
                string candidate = line.Length == 0 ? word : line + WORD_BREAK + word;
                if (LineWidth(candidate) <= limit)
                {
                    line = candidate;
                    continue;
                }

                if (line.Length > 0)
                {
                    lines.Add(line);
                }

                string rest = word;
                while (rest.Length > MAX_UNBROKEN_WORD_LENGTH && LineWidth(rest) > limit)
                {
                    int count = FittingCharacters(rest, limit);
                    lines.Add(rest.Substring(0, count));
                    rest = rest.Substring(count);
                }
                line = rest;
            }

            if (line.Length > 0)
            {
                lines.Add(line);
            }
        }
        return lines;
    }

    private static int FittingCharacters(string text, int limit)
    {
        int count = 1;
        while (count < text.Length && LineWidth(text.Substring(0, count + 1)) <= limit)
        {
            count++;
        }
        return count;
    }

    private static VoxelGrid BuildGrid(List<string> lines)
    {
        int columns = MaxLineWidth(lines);
        int rows = Rows(lines);
        VoxelGrid grid = new VoxelGrid(columns, rows);

        for (int i = 0; i < lines.Count; i++)
        {
            int lineTop = i * LinePitch();
            int x = (columns - LineWidth(lines[i])) / 2;

            foreach (char character in lines[i])
            {
                PixelGlyph glyph = PixelFont.Get(character);
                for (int y = 0; y < glyph.Height; y++)
                {
                    for (int column = 0; column < glyph.Width; column++)
                    {
                        if (glyph.IsFilled(column, y))
                        {
                            grid.SetFilled(x + column, rows - 1 - (lineTop + y), true);
                        }
                    }
                }
                x += glyph.Width + PixelFont.LETTER_SPACING;
            }
        }
        return grid;
    }

    private static int Rows(List<string> lines)
    {
        bool lastLineHasDescender = HasDescender(lines[lines.Count - 1]);
        return (lines.Count - 1) * LinePitch() + PixelFont.ASCENT + (lastLineHasDescender ? PixelFont.DESCENT : 0);
    }

    private static int LinePitch()
    {
        return PixelFont.ASCENT + PixelFont.DESCENT + PixelFont.LINE_GAP;
    }

    private static bool HasDescender(string line)
    {
        foreach (char character in line)
        {
            if (PixelFont.Get(character).HasDescender)
            {
                return true;
            }
        }
        return false;
    }

    private static int LineWidth(string line)
    {
        int width = 0;
        foreach (char character in line)
        {
            width += PixelFont.Get(character).Width;
        }
        return width + Math.Max(line.Length - 1, 0) * PixelFont.LETTER_SPACING;
    }

    private static int MaxLineWidth(List<string> lines)
    {
        int widest = 0;
        foreach (string line in lines)
        {
            widest = Math.Max(widest, LineWidth(line));
        }
        return widest;
    }

    private static int WidestGlyph(List<string> lines)
    {
        int widest = 0;
        foreach (string line in lines)
        {
            foreach (char character in line)
            {
                widest = Math.Max(widest, PixelFont.Get(character).Width);
            }
        }
        return widest;
    }
}

//The laid out text and the size of one cube that makes it fill the available space.
public class PixelTextFit
{
    public static readonly PixelTextFit Empty = new PixelTextFit(new VoxelGrid(0, 0), 0f);

    public VoxelGrid Grid { get; }
    public float CellSize { get; }

    public PixelTextFit(VoxelGrid grid, float cellSize)
    {
        Grid = grid;
        CellSize = cellSize;
    }
}
