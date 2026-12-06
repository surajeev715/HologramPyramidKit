using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;


[Category("Unit")]
public class DoubleClapSensorDecoratorTests
{
    //Returns whatever we tell it: a "clap on command".
    private class FakeClapSensor : IClapSensor
    {
        public bool NextResult;
        public bool Detect(float ratioRmsToBackground, float currentTimeInSeconds) => NextResult;
    }

    private FakeClapSensor _fake;
    private DoubleClapSensorDecorator _sensor;

    [SetUp]
    public void SetUp()
    {
        _fake = new FakeClapSensor();
        _sensor = new DoubleClapSensorDecorator(_fake);
    }

    private bool ClapAt(float time)
    {
        _fake.NextResult = true;
        return _sensor.Detect(0f, time);
    }

    private bool QuietAt(float time)
    {
        _fake.NextResult = false;
        return _sensor.Detect(0f, time);
    }

    [Test]
    public void TwoClapsWithinWindow_IsDoubleClap()
    {
        Assert.IsFalse(ClapAt(0.0f));
        QuietAt(0.2f);
        Assert.IsTrue(ClapAt(0.4f));
    }

    [Test]
    public void SingleClap_IsNoDoubleClap_ButFirstClapIsShown()
    {
        Assert.IsFalse(ClapAt(0.0f));
        Assert.IsTrue(_sensor.HasFirstClapHappened());
        Assert.IsFalse(_sensor.HasSecondClapHappened());
    }
}
