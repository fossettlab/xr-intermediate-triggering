using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlotStationsFromFile : MonoBehaviour
{
    public TextAsset stationFile;
    public GameObject stationMarker;


    // Start is called before the first frame update
    void Start()
    {
        string[] stationsData = stationFile.text.Split("\n"[0]);

        for (int i = 1; i < stationsData.Length; i++)
        {
            string[] stationData = stationsData[i].Split(","[0]);
            float lat = float.Parse(stationData[1]);
            float lon = float.Parse(stationData[2]);

            float cosLat = Mathf.Cos(lat * Mathf.Deg2Rad);
            float cosLon = Mathf.Cos(lon * Mathf.Deg2Rad);
            float sinLat = Mathf.Sin(lat * Mathf.Deg2Rad);
            float sinLon = Mathf.Sin(lon * Mathf.Deg2Rad);
            float rad = 0.99f;

            GameObject stationBox = Instantiate(stationMarker);//GameObject.CreatePrimitive(PrimitiveType.Sphere);
            stationBox.transform.parent = this.transform;
            stationBox.transform.localPosition = new Vector3(rad * cosLat * cosLon, rad * sinLat, rad * cosLat * sinLon);
            stationBox.transform.localEulerAngles = new Vector3(-lat, 450f - lon, 0);
            stationBox.transform.localScale = Vector3.one * 0.005f;

            stationBox.name = stationData[0];
            if (i <= 6)
            {
                stationBox.GetComponent<Renderer>().material.color = Color.yellow;
            }
            else
            {
                stationBox.GetComponent<Renderer>().material.color = Color.cyan;
            }
            

        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
