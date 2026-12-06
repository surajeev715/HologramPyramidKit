using NUnit.Framework;

[Category("Integration")]
public class ActionControllerTests
{
    private const float ACTIVE = LastActionTimeService.ACTIVE_DURATION;

    private SensorContextService _state;
    private LastActionTimeService _lastActions;
    private ActionController _controller;

    [SetUp]
    public void SetUp()
    {
        _state = new SensorContextService();
        _lastActions = new LastActionTimeService();
        _controller = new ActionController(_state, _lastActions);
    }

    [Test]
    public void TriggerClap_SetsClapInContext()
    {
        _controller.TriggerClap(true, 0f);

        ActionContext context = _controller.GetContext();
        Assert.IsTrue(context.HasClap);
        Assert.IsFalse(context.HasBlow);
        Assert.IsFalse(context.HasLight);
    }

    [Test]
    public void TriggerClap_StaysActiveDuringActiveDuration()
    {
        _controller.TriggerClap(true, 0f);
        _controller.Tick(ACTIVE / 2f);

        Assert.IsTrue(_controller.IsClapActive());
    }

    [Test]
    public void TriggerClap_IsNotActiveAfterActiveDuration()
    {
        _controller.TriggerClap(true, 0f);
        _controller.Tick(ACTIVE + 0.1f);

        Assert.IsFalse(_controller.IsClapActive());
    }

    [Test]
    public void TriggerWithFalse_DoesNotRegisterTime()
    {
        _controller.TriggerBlow(false, 5f);

        Assert.AreEqual(float.NegativeInfinity, _lastActions.LastBlowTime);
        Assert.IsFalse(_controller.IsBlowActive());
    }

    [Test]
    public void ResetActions_ClearsAllActions()
    {
        _controller.TriggerClap(true, 0f);
        _controller.TriggerBlow(true, 0f);
        _controller.TriggerLight(true, 0f);

        _controller.ResetActions(0.1f);

        ActionContext context = _controller.GetContext();
        Assert.IsFalse(context.HasClap);
        Assert.IsFalse(context.HasBlow);
        Assert.IsFalse(context.HasLight);
    }

    [Test]
    public void UpdateContext_MergesNewActionsWithCurrent()
    {
        _controller.TriggerClap(true, 0f);
        var incoming = new ActionContext { HasBlow = true };

        ActionContext result = _controller.UpdateContext(incoming, 0.1f);

        Assert.IsTrue(result.HasClap);    //kept from before
        Assert.IsTrue(result.HasBlow);    //added by the incoming context
        Assert.IsFalse(result.HasLight);
    }

    [Test]
    public void GetContext_ReturnsCopy_NotTheInternalState()
    {
        ActionContext context = _controller.GetContext();
        context.HasClap = true;           //changing the copy...

        Assert.IsFalse(_controller.GetContext().HasClap);   //...must not change the controller
    }
}