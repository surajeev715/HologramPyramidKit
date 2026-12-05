
public class SensorHandler
{
    private readonly DoubleClapSensorDecorator _clapSensor;
    private readonly BlowSensor _blowSensor;
    private readonly LightDomainSensor _lightSensor;

    private readonly BackgroundCalibrator _calibrator;

    private const float CALIBRATION_DURATION_IN_SECONDS = 2f;

    private bool _hasCalibrationBeenRequested;


    public SensorHandler(DoubleClapSensorDecorator clapSensor, BlowSensor blowSensor, LightDomainSensor lightSensor, BackgroundCalibrator calibrator)
    {
        _clapSensor = clapSensor;
        _blowSensor = blowSensor;
        _lightSensor = lightSensor;
        _calibrator = calibrator;
        _hasCalibrationBeenRequested = true;
    }

    public static SensorHandler CreateHandler()
    {
        ClapSensor sensor = new ClapSensor();
        return new SensorHandler(new DoubleClapSensorDecorator(sensor), new BlowSensor(), new LightDomainSensor(), new BackgroundCalibrator(new RmsCollector(CALIBRATION_DURATION_IN_SECONDS)));
    }

    public void UpdateContext(float peak, float rms, float brightness, float now, SensorContext context)
    {


        if (!_calibrator.IsCalibrating && !_hasCalibrationBeenRequested)
        {
            float rmsToBackground = (rms / _calibrator.Background);
            // sensors decide, every frame
            bool hasClapOccured = _clapSensor.Detect(rmsToBackground, now);
            bool hasBlowOccured = _blowSensor.Detect(rmsToBackground, now);
            bool hasLightTrigger = false;

            hasLightTrigger = _lightSensor.DetectBrightness(brightness);
            context.SetToNonCalibrationContext();
            context.HasBlow = hasBlowOccured;
            context.HasClap = hasClapOccured;
            context.HasLight = hasLightTrigger;
        }
        else
        {
            context.SetToCalibrationContext();
            RunCalibration(rms, now);
        }


        return;
    }

    private void RunCalibration(float rms,float now)
    {
        if (_hasCalibrationBeenRequested)
        {
            _calibrator.Start(now);
            _hasCalibrationBeenRequested = false;
        }
        else
            _calibrator.Update(rms, now);

    }

    public void Recalibrate()
    {
        _hasCalibrationBeenRequested = true;
    }

    public bool IsReCalibrating() => _calibrator.IsCalibrating;

    public bool HasFirstClapHappened() => _clapSensor.HasFirstClapHappened();

    public bool HasSecondClapHappened() => _clapSensor.HasSecondClapHappened();
}
