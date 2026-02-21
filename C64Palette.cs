// Copyright (C) 2026 Ruben Rojas
// This file is part of C64 Windows Previewer and is licensed under GPLv3.
// Repository: https://github.com/brownyrojas/c64windowspreviewer

using System.Drawing;

namespace C64PreviewHandler
{
    public static class C64Palette
    {
        // Pepto Palette
        public static readonly Color[] Pepto = new Color[]
        {
            ColorTranslator.FromHtml("#000000"), // 0: Black
            ColorTranslator.FromHtml("#FFFFFF"), // 1: White
            ColorTranslator.FromHtml("#813338"), // 2: Red
            ColorTranslator.FromHtml("#75CEC8"), // 3: Cyan
            ColorTranslator.FromHtml("#8E3C97"), // 4: Purple
            ColorTranslator.FromHtml("#56AC4D"), // 5: Green
            ColorTranslator.FromHtml("#2E2C9B"), // 6: Blue
            ColorTranslator.FromHtml("#EDF171"), // 7: Yellow
            ColorTranslator.FromHtml("#8E5029"), // 8: Orange
            ColorTranslator.FromHtml("#553800"), // 9: Brown
            ColorTranslator.FromHtml("#C46C71"), // 10: Light Red
            ColorTranslator.FromHtml("#4A4A4A"), // 11: Dark Grey
            ColorTranslator.FromHtml("#7B7B7B"), // 12: Grey
            ColorTranslator.FromHtml("#A9FF9F"), // 13: Light Green
            ColorTranslator.FromHtml("#706DEB"), // 14: Light Blue
            ColorTranslator.FromHtml("#B2B2B2")  // 15: Light Grey
        };
    }
}