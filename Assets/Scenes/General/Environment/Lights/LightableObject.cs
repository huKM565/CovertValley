using System.Collections.Generic;
using UnityEngine;

public class LightableObject : MonoBehaviour
{
    public List<SpriteRenderer> allLights;
    [SerializeField] private bool _isActive = true;

    public bool IsActive
    {
        get => _isActive;
        set
        {
            if (_isActive == value) return;
            _isActive = value;
            UpdateLights();
        }
    }

    private void OnValidate()
    {
        UpdateLights();
    }

    private void UpdateLights()
    {
        if (allLights == null) return;
        
        foreach (SpriteRenderer light in allLights)
        {
            if (light != null)
            {
                Debug.Log("OK");
                light.gameObject.SetActive(_isActive);
            }
        }
    }
}
