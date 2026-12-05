using System;
using System.Collections.Generic;
using UnityEngine;

public class ShapeSwitcher : MonoBehaviour
{
    [Tooltip("Shapes placed in the scene. Only one of them is shown at a time.")]
    public List<GameObject> shapes = new List<GameObject>();

    [Tooltip("Whether the shapes spin when the scene starts.")]
    public bool spinning = true;

    private int current = 0;

     private float heldPeak, heldRms, holdTimer, crest, crestAtPeak;

    private ShapeSwitchUI _shapeSwitchUI;


    private ShapeReactionDispatcher _dispatcher;


    private TextContext _textContext;

    private EffectsContext _effectsContext;


    private int _selectedVariant = RemoteProtocol.NO_INDEX;

    //Only set in the web build, other platforms have no remote link.
    private RemoteLink _remoteLink;

    //Only set when this device joined a host as a remote. It then shows no hologram, only the remote's buttons.
    private RemoteDeviceUI _remoteDeviceUI;

    //ActionController
    private ActionController _actionController;

    private MeasurementController _measurementController;

    private SensorOptIn _sensorOptIn;

    private TextController _textController;

    public void SetShapes(List<GameObject> shapes)
    {
        if (shapes == null)
        {
            throw new ArgumentNullException(nameof(shapes), "Shape list cannot be null!");
        }
        this.shapes = shapes;
        Debug.Log($"[ShapeSwitcher] Shapes zugewiesen. Anzahl: {this.shapes.Count}");
    }

    public void StartSwitcher()
    {
        if (shapes == null || shapes.Count == 0)
        {
            Debug.LogWarning("[ShapeSwitcher] StartSwitcher aufgerufen, aber 'shapes' ist leer!");
            return;
        }
        Show(0);
        SetSpinning(spinning);
    }

    public void Show(int index)
    {
        if (shapes == null || shapes.Count == 0) return;

        // Sicherstellen, dass der Index innerhalb der Grenzen bleibt
        current = Mathf.Clamp(index, 0, shapes.Count - 1);

        for (int i = 0; i < shapes.Count; i++)
        {
            if (shapes[i] != null)
            {
                bool shouldBeActive = (i == current);
                shapes[i].SetActive(shouldBeActive);
            }
        }

        Debug.Log($"[ShapeSwitcher] Zeige Form Index {current}: {shapes[current].name}");
    }

    public void SetSpinning(bool value)
    {
        spinning = value;

        foreach (GameObject shape in shapes)
        {
            if (shape == null) continue;

            foreach (CubeAnimation animation in shape.GetComponentsInChildren<CubeAnimation>(true))
            {
                animation.enabled = spinning;
            }
        }
    }

    public GameObject GetCurrentShape()
    {
        return (shapes == null || current >= shapes.Count) ? null : shapes[current];
    }

    public int CurrentIndex => current;
    public IShapeCycler GetCyclerOfCurrentShape()
    {
        return shapes[current].GetComponentInChildren<IShapeCycler>();
    }

    public void HideShapes()
    {
        foreach (GameObject shape in shapes)
        {
            if (shape != null)
            {
                shape.SetActive(false);
            }
        }
    }

}