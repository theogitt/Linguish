using System;
using Unity.GraphToolkit.Editor;
using Unity.Mathematics;
using UnityEngine;

public class GraphemeDragger : MonoBehaviour
{
    private bool isDragging = false;
    private RectTransform rectTransform;
    private static RectTransform currentlyHeldTransform = null;
    private Vector3 resetPosition;
    private bool duplicateCreated = false;
    [SerializeField] private Grapheme grapheme;
    [SerializeField] private int rotation = 0;
    [SerializeField] GameObject gameObjec;
    [SerializeField] Transform icon;
    
    private void Awake()
    {
        resetPosition = transform.position;
    }
    private void Start() {
        rectTransform = GetComponent<RectTransform>();
    }

    private void OnEnable() {
        if(duplicateCreated) Destroy(this.gameObject);
    }
    public void toggleDrag()
    {
        Debug.Log("Running");
        if(currentlyHeldTransform != null)
        {
            if(currentlyHeldTransform != rectTransform) return;
        }
        if(!this.duplicateCreated)createDuplicate();
        this.duplicateCreated = true;
        this.isDragging = !this.isDragging;
        if (!this.isDragging)
        {
            FindAnyObjectByType<GlyphGrid>().snapToGrid(rectTransform);
            currentlyHeldTransform = null;
        }
        else
        {
            currentlyHeldTransform = rectTransform;
        }
    }

    public void createDuplicate()
    {
        Instantiate(gameObject, resetPosition, Quaternion.Euler(Vector3.zero), transform.parent);
    }

    private void Update() {
        if(isDragging) rectTransform.position = Input.mousePosition;
        
        if(Input.GetMouseButtonDown(1) && isDragging)
        {
            this.rotation = (this.rotation+1)%4;
            icon.rotation = Quaternion.Euler(new Vector3(0,0,90 * this.rotation));
        }
    }

    public Grapheme getGrapheme()
    {
        return this.grapheme;
    }

    public int getRotation()
    {
        return this.rotation;
    }
}
