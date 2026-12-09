using System;
using System.Collections.Generic;
using UnityEngine;

//Shows one balloon at a time and switches to another one with Select(), like the lion switches between its animations.
public class BalloonCycler : MonoBehaviour, IShapeCycler
{
    [Serializable]
    public class RecoloredBalloon
    {
        [Tooltip("The balloon that is shown, one from the balloons list.")]
        public GameObject balloon;

        [Tooltip("The balloon's material that is replaced.")]
        public Material from;

        [Tooltip("The material it is replaced with.")]
        public Material to;
    }

    [Tooltip("Recolored balloons, listed before the balloons below.")]
    public RecoloredBalloon[] recoloredBalloons = new RecoloredBalloon[0];

    [Tooltip("The balloons to switch between, in order. Only one of them is shown at a time.")]
    public GameObject[] balloons = new GameObject[0];

    private int current = 0;

    private readonly Dictionary<Renderer, Material[]> _originalMaterials = new Dictionary<Renderer, Material[]>();

    void OnEnable()
    {
        //Start with the first balloon whenever the figure is shown again.
        current = 0;
        ShowCurrent();
    }

    public int Count
    {
        get { return recoloredBalloons.Length + balloons.Length; }
    }

    public int CurrentIndex
    {
        get { return current; }
    }

    public string CurrentName
    {
        get { return NameAt(current); }
    }

    //The name of the balloon's GameObject, e.g. "Star". A recolored balloon adds its new material, e.g. "Star (Balloon Red)".
    public string NameAt(int index)
    {
        if (index < 0 || index >= Count)
        {
            return "";
        }

        if (index < recoloredBalloons.Length)
        {
            RecoloredBalloon recolored = recoloredBalloons[index];
            string balloonName = recolored.balloon != null ? recolored.balloon.name : "";
            return recolored.to != null ? balloonName + " (" + recolored.to.name + ")" : balloonName;
        }

        GameObject balloon = BalloonAt(index - recoloredBalloons.Length);
        return balloon != null ? balloon.name : "";
    }

    public void Select(int index)
    {
        if (index < 0 || index >= Count || index == current)
        {
            return;
        }

        current = index;
        ShowCurrent();
    }

    void ShowCurrent()
    {
        RestoreMaterials();

        RecoloredBalloon recolored = current < recoloredBalloons.Length ? recoloredBalloons[current] : null;
        GameObject shown = recolored != null ? recolored.balloon : BalloonAt(current - recoloredBalloons.Length);

        for (int i = 0; i < balloons.Length; i++)
        {
            balloons[i].SetActive(balloons[i] == shown);
        }

        if (recolored != null)
        {
            Recolor(recolored);
        }
    }

    GameObject BalloonAt(int index)
    {
        return index >= 0 && index < balloons.Length ? balloons[index] : null;
    }

    void Recolor(RecoloredBalloon recolored)
    {
        foreach (Renderer renderer in recolored.balloon.GetComponentsInChildren<Renderer>(true))
        {
            Material[] materials = renderer.sharedMaterials;
            bool isChanged = false;
            for (int i = 0; i < materials.Length; i++)
            {
                if (materials[i] == recolored.from)
                {
                    materials[i] = recolored.to;
                    isChanged = true;
                }
            }

            if (isChanged)
            {
                _originalMaterials[renderer] = renderer.sharedMaterials;
                renderer.sharedMaterials = materials;
            }
        }
    }

    void RestoreMaterials()
    {
        foreach (KeyValuePair<Renderer, Material[]> original in _originalMaterials)
        {
            if (original.Key != null)
            {
                original.Key.sharedMaterials = original.Value;
            }
        }
        _originalMaterials.Clear();
    }
}
