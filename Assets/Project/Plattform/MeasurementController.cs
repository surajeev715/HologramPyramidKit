using System;
using System.Collections.Generic;
using System.Text;

public class MeasurementController : IMeasurementSource
{
    private readonly IMicrophoneInputHandler _microphoneInputHandler;
    private readonly WebLightInputHandler _webLightInput;

    private static readonly MeasurementContext NOTHING_MEASURED = new MeasurementContext(0, 0, 0);

    private MeasurementContext _previousMeasurement;

    public bool IsRunning { get; private set; }

    public bool IsMicrophoneReady => IsRunning && _microphoneInputHandler.IsReady();

    public MeasurementController()
    {
        _webLightInput = new WebLightInputHandler();

#if UNITY_EDITOR
        _microphoneInputHandler = new EditorMicrophoneInputHandler();
#elif UNITY_WEBGL
        _microphoneInputHandler = new WebMicrophoneInputHandler();
#else
        throw new System.PlatformNotSupportedException();
#endif
        _previousMeasurement = NOTHING_MEASURED;
    }

    public void Start()
    {
        if (IsRunning)
        {
            return;
        }
        IsRunning = true;
        _microphoneInputHandler.Start();
        _webLightInput.Start();
    }

    public void Stop()
    {
        if (!IsRunning)
        {
            return;
        }
        IsRunning = false;
        _microphoneInputHandler.Stop();
        _webLightInput.Stop();
        _previousMeasurement = NOTHING_MEASURED;
    }

    public MeasurementContext Measure()
    {
        if (!IsRunning)
        {
            return NOTHING_MEASURED;
        }

        float peak = _microphoneInputHandler.MeasureLoudness();
        float rms = _microphoneInputHandler.GetLastRms();
        float brightness = _webLightInput.MeasureBrightness();

        MeasurementContext newMeasurement = new MeasurementContext(rms, peak, brightness);

        _previousMeasurement = newMeasurement;
        return newMeasurement;
    }

    public MeasurementContext GetPreviousMeasurement()
    {
        return _previousMeasurement;
    }
}