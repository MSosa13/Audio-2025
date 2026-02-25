using UnityEngine;
using System.Collections.Generic;
public class PerilTerrain : MonoBehaviour
{

    public int width = 256;         // Width of the terrain
    public int height = 256;        // Height of the terrain
    public float scale = 20f;       // Scale of the terrain features
    public float heightMultiplier = 2f;  // Multiplier for terrain height
    public float offsetX = 100f;    // Horizontal offset for noise
    public float offsetY = 100f;    // Vertical offset for noise

    public Terrain tr;


    void Start()
    {
        //chunk = new int[width, depth, height];
        tr = GetComponent<Terrain>();
        GenerateTerrain();

    }

    void GenerateTerrain()
    {
        float[,] heights = new float[width, height];

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                // Sample Perlin noise to get a height value
                float xCoord = (float)x / width * scale + offsetX;
                float yCoord = (float)y / height * scale + offsetY;

                float perlinValue = Mathf.PerlinNoise(xCoord, yCoord);
                heights[x, y] = perlinValue * heightMultiplier;

            }
        }
    }
}