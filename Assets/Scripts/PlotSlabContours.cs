using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlotSlabContours : MonoBehaviour
{

    public TextAsset contourTextFile;
    public GameObject segement;

    // Start is called before the first frame update
    void Start()
    {
        string[] contourList = contourTextFile.text.Split("#"[0]);
        
        foreach (var contour in contourList)
        {
            string[] vertices = contour.Split("\n"[0]);
            GameObject newContour = Instantiate(segement);
            newContour.transform.parent = this.transform;
            newContour.GetComponent<LineRenderer>().positionCount = vertices.Length - 2;
            print(vertices.Length);
            for (int i = 1; i < vertices.Length - 1; i++)
            {
                string[] vertexInfo = vertices[i].Split("\t"[0]);
                
                float lon = float.Parse(vertexInfo[0]);
                float lat = float.Parse(vertexInfo[1]);
                float dep = -float.Parse(vertexInfo[2]);

                float cosLat = Mathf.Cos(lat * Mathf.Deg2Rad);
                float sinLat = Mathf.Sin(lat * Mathf.Deg2Rad);
                float cosLon = Mathf.Cos(lon * Mathf.Deg2Rad);
                float sinLon = Mathf.Sin(lon * Mathf.Deg2Rad);

                float rad = 0.99f - (dep / 6371);
                newContour.GetComponent<LineRenderer>().SetPosition(i - 1, new Vector3(rad * cosLat * cosLon, rad * sinLat, rad * cosLat * sinLon));
            }

            newContour.transform.localPosition = Vector3.zero;
            newContour.transform.localRotation = Quaternion.identity;
            newContour.transform.localScale = Vector3.one;
        }

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
