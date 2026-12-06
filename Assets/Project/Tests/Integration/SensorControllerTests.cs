using NUnit.Framework;

[Category("Integration")]
public class SensorControllerTests
{
    private const float FRAME = 1f / 60f;
    private const float CALIBRATION_IN_SECONDS = 0.1f;
    private const float QUIET_RMS = 0.001f;
    private const float DARK = 0f;

    private SensorController _controller;
    private float _now;

    [SetUp]
    public void SetUp()
    {
        var handler = new SensorHandler(
            new DoubleClapSensorDecorator(new ClapSensor()),
            new BlowSensor(),
            new LightDomainSensor(),
            new BackgroundCalibrator(new RmsCollector(CALIBRATION_IN_SECONDS)));
        _controller = new SensorController(handler);
        _now = 0f;
    }

    private ActionContext Evaluate(ActionContext pressed)
    {
        ActionContext result = _controller.EvaluateMeasurementsAndDecideAction(QUIET_RMS, QUIET_RMS, DARK, _now, pressed);
        _now += FRAME;
        return result;
    }

    private void FinishCalibration()
    {
        Evaluate(new ActionContext());
        while (_controller.IsRecalibrating())
        {
            Evaluate(new ActionContext());
        }
    }

    [Test]
    public void PressedActions_AreAddedToTheResult()
    {
        FinishCalibration();
        var pressed = new ActionContext(hasClap: true, hasBlow: false, hasLight: true, isCalibrating: false);

        ActionContext result = Evaluate(pressed);

        Assert.IsTrue(result.HasClap);
        Assert.IsFalse(result.HasBlow);
        Assert.IsTrue(result.HasLight);
    }

    [Test]
    public void NothingPressed_InQuiet_HasNoActions()
    {
        FinishCalibration();

        ActionContext result = Evaluate(new ActionContext());

        Assert.IsFalse(result.HasClap);
        Assert.IsFalse(result.HasBlow);
        Assert.IsFalse(result.HasLight);
    }

    [Test]
    public void PressedActions_PassThrough_EvenDuringCalibration()
    {
        //Buttons keep working while the sensors calibrate.
        var pressed = new ActionContext(hasClap: false, hasBlow: true, hasLight: false, isCalibrating: false);

        ActionContext result = Evaluate(pressed);

        Assert.IsTrue(result.IsCalibrating);
        Assert.IsTrue(result.HasBlow);
    }

    [Test]
    public void Recalibrate_StartsCalibrationOnNextEvaluation()
    {
        FinishCalibration();

        _controller.Recalibrate();
        ActionContext result = Evaluate(new ActionContext());

        Assert.IsTrue(result.IsCalibrating);
        Assert.IsTrue(_controller.IsRecalibrating());
    }
}