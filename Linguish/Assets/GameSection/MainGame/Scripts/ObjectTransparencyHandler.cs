using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

public class ObjectTransparencyHandler : MonoBehaviour
{
    [SerializeField][Range(0,1)] private float transparency = 0.4f;
    [SerializeField] LayerMask wallLayer;
    Transform player;
    List<Transform> recentlyHitObjects = new List<Transform>();

    private void Update() {
        makeBlockingObjectsTransparent();
    }

    private void makeBlockingObjectsTransparent()
    {        
        if(player == null) return;
        RaycastHit[] hits = Physics.RaycastAll(Camera.main.transform.position, player.position - Camera.main.transform.position, Vector3.Distance(player.position, Camera.main.transform.position), wallLayer);

        foreach(RaycastHit hit in hits)
        {
            if (!recentlyHitObjects.Contains(hit.transform))
            {                
                recentlyHitObjects.Add(hit.transform);
                setOpacity(hit.transform, transparency);
            }
        }
        
        if(hits.Length != recentlyHitObjects.Count)
        {
            List<Transform> transforms = hits.Select(hit => hit.transform).ToList();
            List<Transform> missingTransforms = recentlyHitObjects.Except(transforms).ToList();
            foreach(Transform t in missingTransforms)
            {
                setOpacity(t, 1);
                recentlyHitObjects.Remove(t);
            }
        }
    }

    private void setOpacity(Transform transform, float opacity)
    {
        Renderer renderer = transform.GetComponent<Renderer>();
        Color c = renderer.material.color;
        c.a = opacity;
        renderer.material.color = c;
    }

    private void Start() {
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }
}
