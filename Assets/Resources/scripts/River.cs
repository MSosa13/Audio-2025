using UnityEngine;

public class River : MonoBehaviour
{
    Mesh mesh;
    Vector3[] baseVertices;

    public float scale = 2f;
    public float height = 0.2f;
    public float speed = 1f;


    public Transform player;

    private void Start()
    {
        mesh = GetComponent<MeshFilter>().mesh;
        baseVertices = mesh.vertices;

    }

    private void Update()
    {
        AnimateWater();
    }

    void AnimateWater()
    {
        Vector3[] vertices = new Vector3[baseVertices.Length];

        for (int i = 0; i < vertices.Length; i++)
        {
            Vector3 v = baseVertices[i];
            v.y = Mathf.PerlinNoise(v.x * scale + Time.time * speed, v.z * scale) * height;
            vertices[i] = v;
        }

        mesh.vertices = vertices;
        mesh.RecalculateBounds();
    }

}
