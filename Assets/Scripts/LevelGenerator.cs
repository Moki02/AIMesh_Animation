using UnityEngine;
using UnityEngine.AI;

public class LevelGenerator : MonoBehaviour
{
    public GameObject platformPrefab;
    public Material lowMat, midMat, highMat;

    private readonly Vector3 lowPos = new Vector3(0, 0, 0);
    private readonly Vector3 midPos = new Vector3(0, 2, 8);
    private readonly Vector3 highPos = new Vector3(0, 5, 18);
    private readonly Vector3 platformScale = new Vector3(5, 0.5f, 5);

    void Start()
    {
        GenerateLevel();
    }

    [ContextMenu("Generate Level")]
    void GenerateLevel()
    {
        foreach (Transform child in transform) { Destroy(child.gameObject); }

        CreatePlatform("Low Platform", lowPos, lowMat);
        CreatePlatform("Mid Platform", midPos, midMat);
        CreatePlatform("High Platform", highPos, highMat);

        CreateOffMeshLink("Link Low-Mid", lowPos, midPos);
        CreateOffMeshLink("Link Mid-High", midPos, highPos);
    }

    void CreatePlatform(string name, Vector3 pos, Material mat)
    {
        GameObject p = GameObject.CreatePrimitive(PrimitiveType.Cube);
        p.name = name;
        p.transform.parent = transform;
        p.transform.position = pos;
        p.transform.localScale = platformScale;
        
        if (mat != null)
            p.GetComponent<Renderer>().material = mat;
            
        p.isStatic = true; 
    }

    void CreateOffMeshLink(string name, Vector3 start, Vector3 end)
    {
        GameObject linkFn = new GameObject(name);
        linkFn.transform.parent = transform;
        
        OffMeshLink link = linkFn.AddComponent<OffMeshLink>();
        link.startTransform = CreateLinkAnchor(linkFn.transform, start + Vector3.up * 0.5f);
        link.endTransform = CreateLinkAnchor(linkFn.transform, end + Vector3.up * 0.5f);
        link.costOverride = -1;
        link.biDirectional = true;
        link.activated = true;
        link.autoUpdatePositions = true;
    }

    Transform CreateLinkAnchor(Transform parent, Vector3 pos)
    {
        GameObject anchor = new GameObject("Anchor");
        anchor.transform.parent = parent;
        anchor.transform.position = pos;
        return anchor.transform;
    }
}
