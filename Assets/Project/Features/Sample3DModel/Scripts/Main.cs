using System.Collections.Generic;
using UnityEngine;
public class Main : MonoBehaviour

{
    private FiguresLoader loader;
    private ShapeSwitcher switcher;

    private RemoteDeviceUI _remoteDeviceUI;

    private RemoteLink _remoteLink;

    private TextController _textController;

    private ActionController _actionController;

    private SensorOptInController _sensorOptInController;

    private SensorController _sensorController;

    private MeasurementController _measurementController;

    private float heldPeak, heldRms, holdTimer, crest, crestAtPeak;
    private float gate = 0.17f;
    private float lastDuration;

    private EffectsContext _effectsContext;

    private HostScreenUI _hostScreenUI;

    private ShapeSwitchUI _shapeSwitchUI;

    private ShapeReactionDispatcher _dispatcher;
    private RemoteLinkUI _remoteLinkUI;

    private TextContext _textContext;

    private int _selectedVariant = RemoteProtocol.NO_INDEX;

    private Hologram _hologram;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        loader = GetComponent<FiguresLoader>();
        switcher = GetComponent<ShapeSwitcher>();
        _hologram  = FindAnyObjectByType<Hologram>();


        List<GameObject> prefabs = loader.getPrefabs();
        switcher.SetShapes(AddPrefabsToSceneAndGetItsInstances(prefabs));
        switcher.StartSwitcher();

        SetUpDependancies();
    }

    private List<GameObject> AddPrefabsToSceneAndGetItsInstances(List<GameObject> prefabs)
    {
        List<GameObject> sceneInstances = new List<GameObject>();
        foreach (GameObject prefab in prefabs)
        {
            if (prefab == null) continue;

            // 1. Erstelle die echte Kopie in der Szene
            GameObject instance = Instantiate(prefab);

            // 2. Name aufräumen (entfernt das "(Clone)" am Ende des Namens)
            instance.name = prefab.name;

            // 3. Sofort unsichtbar machen!
            instance.SetActive(false);

            // 4. In die Szene-Liste speichern
            sceneInstances.Add(instance);
        }
        return sceneInstances;
    }
    // Update is called once per frame
    void Update()
    {
        RunPipeline();
    }

    //UI of the Program
    void OnGUI()
    {
        if (IsRemote())
        {
            _remoteDeviceUI.Draw(_remoteLink, _textController, _actionController, _sensorOptInController, _sensorController);
            return;
        }

        IShapeCycler cycler = switcher.GetCyclerOfCurrentShape();

        MeasurementContext previousMeasurements = _measurementController.GetPreviousMeasurement();
        SensorDebugData debugData = new SensorDebugData
        {
            Peak = previousMeasurements.Peak,
            HeldPeak = heldPeak,
            Rms = previousMeasurements.Rms,
            HeldRms = heldRms,
            Crest = crest,
            CrestAtPeak = crestAtPeak,
            LastDuration = lastDuration,
            Gate = gate,
            Brightness = previousMeasurements.Brightness,
            Context = _actionController.GetContext()
        };

        bool spinning = switcher.spinning;
        GameObject currentShape = switcher.GetCurrentShape();
        _hostScreenUI.Draw(cycler, spinning, _remoteLink, debugData, _actionController, ShapeFeatureDetector.Detect(currentShape), _textController, _effectsContext, _sensorOptInController, _sensorController);
    }

    private bool IsRemote() => _remoteDeviceUI != null;

    private void SetUpDependancies()
    {
        _shapeSwitchUI = new ShapeSwitchUI(switcher);
        _dispatcher = new ShapeReactionDispatcher();
        _textContext = new TextContext("Connect and Write");
        _effectsContext = new EffectsContext();
        var sensorContextService = new SensorContextService();
        var lastActionTimeService = new LastActionTimeService();
        _actionController = new ActionController(sensorContextService, lastActionTimeService);
        _sensorController = new SensorController();
        _measurementController = new MeasurementController();
        _sensorOptInController = new SensorOptInController(_measurementController, _sensorController);
        _textController = new TextController(_textContext);

#if UNITY_WEBGL && !UNITY_EDITOR
        WebRemoteLinkPlatform remoteLinkPlatform = new WebRemoteLinkPlatform();
        _remoteLink = new RemoteLink(remoteLinkPlatform, Application.absoluteURL, Application.streamingAssetsPath, new ShapeSwitcherControls(switcher, _textContext, _effectsContext));
        if (_remoteLink.IsRemote)
        {
            _remoteDeviceUI = new RemoteDeviceUI();
            switcher.HideShapes();
            _hologram.Hide();
        }
        else
        {
            _remoteLinkUI = new RemoteLinkUI(remoteLinkPlatform);
        }
#endif
        var _debugUI = new SensorDebugUI();
        _hostScreenUI = new HostScreenUI(_shapeSwitchUI, _remoteLinkUI, _debugUI, new ActionButtonsUI(), new TextInputUI(), new EffectButtonsUI(), new SensorUI());
    }

    public void RunPipeline()
    {

        //Messages from other devices that arrived since the last frame
        _remoteLink?.ProcessIncoming(Time.unscaledTime);

        //Sensors are opt-in: without them nothing is measured and only the buttons count
        _sensorOptInController.Apply();

        //Measurements
        MeasurementContext measurements = _measurementController.Measure();

        //Sensor COntroller
        ActionContext actionContext = _sensorOptInController.Decide(measurements, Time.time, _actionController.GetContext());

        //Text Context
        TextContext textContext = _textController.GetContext();

        //for debugging
        holdTimer -= Time.deltaTime;
        if (holdTimer <= 0f) { heldPeak = 0f; heldRms = 0f; holdTimer = 2f; }
        if (measurements.Peak > heldPeak)          // new loudest moment in this 2 s window
            crestAtPeak = crest;
        heldPeak = Mathf.Max(heldPeak, measurements.Peak);
        heldRms = Mathf.Max(heldRms, measurements.Rms);


        //Host: adds what the remotes detected. Remote: sends what was just detected to the host.
        _remoteLink?.Apply(actionContext, _textContext, Time.unscaledTime);

        //Updates Context of the Controller
        actionContext = _actionController.UpdateContext(actionContext, Time.time);
        _actionController.Tick(Time.time);
        _textController.SetContext(_textContext);

        //A remote has no shapes on screen that could react, its results went to the host above.
        if (!IsRemote())
        {
            //The variant dropdown was drawn in OnGUI() after the last frame
            _selectedVariant = _shapeSwitchUI.ConsumeSelectedVariant();
            _dispatcher.Dispatch(actionContext, _textContext, _effectsContext, switcher.GetCurrentShape(), _selectedVariant);
        }

        _actionController.ResetActions(Time.time);
    }
}
