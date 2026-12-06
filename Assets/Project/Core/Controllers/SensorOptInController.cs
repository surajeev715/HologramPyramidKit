public class SensorOptInController
{
    private readonly IMeasurementSource _measurements;
    private readonly SensorController _sensors;

    private bool _isDetecting;

    public bool IsWanted { get; set; }

    public SensorOptInController(IMeasurementSource measurements, SensorController sensors)
    {
        _measurements = measurements;
        _sensors = sensors;
    }

    public void Apply()
    {
        if (IsWanted && !_measurements.IsRunning)
        {
            _measurements.Start();
        }
        else if (!IsWanted && _measurements.IsRunning)
        {
            _measurements.Stop();
        }
    }

    public ActionContext Decide(MeasurementContext measurements, float now, ActionContext pressed)
    {
        bool isReady = _measurements.IsMicrophoneReady;
        if (isReady && !_isDetecting)
        {
            _sensors.Recalibrate();
        }
        _isDetecting = isReady;

        if (!isReady)
        {
            return new ActionContext(pressed.HasClap, pressed.HasBlow, pressed.HasLight, false);
        }
        return _sensors.EvaluateMeasurementsAndDecideAction(measurements.Peak, measurements.Rms, measurements.Brightness, now, pressed);
    }
}
