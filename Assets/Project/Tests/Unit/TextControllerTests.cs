using NUnit.Framework;

[Category("Unit")]
public class TextControllerTests
{
    //The text shown before each test. Rejected input must leave it unchanged.
    private const string INITIAL_TEXT = "Hello";

    private TextContext _context;
    private TextController _controller;

    [SetUp]
    public void SetUp()
    {
        _context = new TextContext(INITIAL_TEXT);
        _controller = new TextController(_context);
    }

    [Test]
    public void WriteText_ShortText_IsAcceptedAndShown()
    {
        bool accepted = _controller.WriteText("Hallo Welt");

        Assert.IsTrue(accepted);
        Assert.AreEqual("Hallo Welt", _controller.GetContext().Text);
    }

    [Test]
    public void WriteText_ExactlyMaxLength_IsAccepted()
    {
        string text = new string('a', TextController.MAX_NUMBER_OF_CHARACTERS);

        Assert.IsTrue(_controller.WriteText(text));
        Assert.AreEqual(text, _controller.GetContext().Text);
    }

    [Test]
    public void WriteText_TooLong_IsRejectedAndInitialTextStays()
    {
        string text = new string('a', TextController.MAX_NUMBER_OF_CHARACTERS + 1);

        Assert.IsFalse(_controller.WriteText(text));
        Assert.AreEqual(INITIAL_TEXT, _controller.GetContext().Text);
    }

    [Test]
    public void WriteText_Null_IsRejectedAndInitialTextStays()
    {
        Assert.IsFalse(_controller.WriteText(null));
        Assert.AreEqual(INITIAL_TEXT, _controller.GetContext().Text);
    }

    [Test]
    public void SetContext_ReplacesTheContext()
    {
        var other = new TextContext("Other");

        _controller.SetContext(other);

        Assert.AreSame(other, _controller.GetContext());
    }
}