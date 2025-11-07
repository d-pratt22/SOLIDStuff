﻿using UnityEngine;
using UnityEngine.SceneManagement;

public class SelectionManager : MonoBehaviour
{
    [SerializeField] private string selectableTag = "Selectable";
    
    private HighlightSelectionResponse _selectionResponse;

    private Transform _selection;

    private void Awake()
    {
        SceneManager.LoadScene("Environment", LoadSceneMode.Additive);
        SceneManager.LoadScene("UI", LoadSceneMode.Additive);
    }

    private void Update()
    {
        if (_selection != null)
        {
            var selection = _selection;
                _selectionResponse.OnDeselect(_selection);
        }

        var ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        
        _selection = null;
        if (Physics.Raycast(ray, out var hit))
        {
            var selection = hit.transform;
            if (selection.CompareTag(selectableTag))
            {
                _selection = selection;
            }
        }

        if (_selection != null)
        {
            var selection = _selection;
                _selectionResponse.OnSelect(_selection);
        }
    }
}

 //stopped at 8:38 on the first video
 
internal class HighlightSelectionResponse : MonoBehaviour
{
    [SerializeField] public Material highlightMaterial;
    [SerializeField] public Material defaultMaterial;
    
    public void OnSelect(Transform selection)
    {
        var selectionRenderer = selection.GetComponent<Renderer>();
        if (selectionRenderer != null)
        {
            selectionRenderer.material = this.highlightMaterial;
        }
    }

    public void OnDeselect(Transform selection)
    {
        var selectionRenderer = selection.GetComponent<Renderer>();
        if (selectionRenderer != null)
        {
            selectionRenderer.material = this.defaultMaterial;
        }
    }
}