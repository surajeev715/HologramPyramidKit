using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

public class SensorController
{
    private readonly SensorHandler _sensorHandler;

    public SensorController() : this(SensorHandler.CreateHandler()) { }
    public SensorController(SensorHandler sensorHandler) => _sensorHandler = sensorHandler;

    public ActionContext EvaluateMeasurementsAndDecideAction(float peak, float rms, float brightness, float now, ActionContext pressed)
    {
        ActionContext context = new ActionContext();
        _sensorHandler.UpdateContext(peak, rms, brightness, now, context);  

        context.HasClap |= pressed.HasClap;
        context.HasBlow |= pressed.HasBlow;
        context.HasLight |= pressed.HasLight;
        return context;
    }

    public void Recalibrate()
    {
        _sensorHandler.Recalibrate();
    }

    public bool IsRecalibrating() => _sensorHandler.IsReCalibrating();

    public bool HasFirstClapHappened() => _sensorHandler.HasFirstClapHappened();

    public bool HasSecondClapHappened() => _sensorHandler.HasSecondClapHappened();

}