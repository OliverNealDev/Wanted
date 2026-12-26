using System.Collections.Generic;
using NavMeshPlus.Components;
using UnityEngine;
using System.Collections;

public class proceduralMap : MonoBehaviour
{
    [SerializeField] private GameObject treePrefab;
    private List<GameObject> treeObjects = new List<GameObject>();
    
    [SerializeField] private GameObject bushPrefab;
    private List<GameObject> bushObjects = new List<GameObject>();
    
    private Vector2 position;
    
    // The whole forest before the first picture, not a tree a frame while someone's already running through it.
    IEnumerator Start()
    {
        for (int i = 0; i < 20000 && treeObjects.Count < 250; i++) GenerateTree();
        for (int i = 0; i < 2000 && bushObjects.Count < 30; i++) GenerateBush();
        yield return null;
        autoBake.instance.Bake();
        yield return null;
        yield return null;
        Web.Ready();
    }

    void GenerateTree()
    {
        bool randomBool = Random.Range(0f, 1f) < 0.5f;
        if (randomBool)
        {
            position = new Vector2(Random.Range(-56f, 56f), Random.Range(14f, 45));
        }
        else
        {
            position = new Vector2(Random.Range(-56f, 56f), Random.Range(-9f, -40));
        }
        
        for (int i = 0; i < bushObjects.Count; i++)
        {
            if (Vector2.Distance(bushObjects[i].transform.position, position) < 2.5f)
            {
                return; // Too close to another bush, don't spawn
            }
        }
        for (int i = 0; i < treeObjects.Count; i++)
        {
            if (Vector2.Distance(treeObjects[i].transform.position, position) < 2.5f)
            {
                return; // Too close to another tree, don't spawn
            }
        }
        
        GameObject tree = Instantiate(treePrefab, position, Quaternion.identity);
        treeObjects.Add(tree);
    }

    public void GenerateBush()
    {
        bool randomBool = Random.Range(0f, 1f) < 0.5f;
        if (randomBool)
        {
            position = new Vector2(Random.Range(-56f, 56f), Random.Range(7f, 45));
        }
        else
        {
            position = new Vector2(Random.Range(-56f, 56f), Random.Range(-4f, -40));
        }
        
        for (int i = 0; i < bushObjects.Count; i++)
        {
            if (!bushObjects[i]) continue;
            
            if (Vector2.Distance(bushObjects[i].transform.position, position) < 2.5f)
            {
                return; // Too close to another bush, don't spawn
            }
        }
        for (int i = 0; i < treeObjects.Count; i++)
        {
            if (Vector2.Distance(treeObjects[i].transform.position, position) < 2.5f)
            {
                return; // Too close to another bush, don't spawn
            }
        }
        
        GameObject bush = Instantiate(bushPrefab, position, Quaternion.identity);
        bushObjects.Add(bush);
    }
}
