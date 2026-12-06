using System;
using System.Collections.Generic;
using System.Text;

public class TextController
{
    private TextContext _context;

    public static readonly int MAX_NUMBER_OF_CHARACTERS = 30;

    public TextController(TextContext context) => _context = context;

    public bool WriteText(string text)
    {
        if (string.IsNullOrEmpty(text) || text.Length > MAX_NUMBER_OF_CHARACTERS)
            return false;

        _context.Text = text;

        return true;
    }

    public void SetContext(TextContext newContext){
        _context = newContext;
    }

    public TextContext GetContext()
    {
        return _context;
    }
}