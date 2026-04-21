using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlateBoundariesFromWeb : MonoBehaviour
{

    string boundariesURL = "http://peterbird.name/oldFTP/PB2002/PB2002_boundaries.dig.txt";
    public GameObject segement;

    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(DownloadBoundaries());
    }

    IEnumerator DownloadBoundaries()
    {
        WWW w = new WWW(boundariesURL);
        yield return w;

        string[] dataText = w.text.Split(new string[] { "*** end of line segment ***\r\n" }, System.StringSplitOptions.None);

        for (int i = 0; i < dataText.Length - 1; i++)
        {
            GameObject newSegement = Instantiate(segement);
            newSegement.transform.parent = this.transform;

            string[] segementText = dataText[i].Split("\n"[0]);

            newSegement.GetComponent<LineRenderer>().positionCount = segementText.Length - 2;

            for (int j = 0; j < segementText.Length - 1; j++)
            {
                if (j==0)
                {
                    char boundaryType = segementText[j][2];
                    if (boundaryType == '-') 
                    {
                        newSegement.GetComponent<LineRenderer>().startColor = Color.red;
                        newSegement.GetComponent<LineRenderer>().endColor = Color.red;
                    }
                }
                else
                {
                    string[] lineText = segementText[j].Split(","[0]);
                    float longitude = float.Parse(lineText[0]);
                    float latitude = float.Parse(lineText[1]);

                    float cosLat = Mathf.Cos(latitude * Mathf.Deg2Rad);
                    float sinLat = Mathf.Sin(latitude * Mathf.Deg2Rad);
                    float cosLon = Mathf.Cos(longitude * Mathf.Deg2Rad);
                    float sinLon = Mathf.Sin(longitude * Mathf.Deg2Rad);

                    float rad = 0.99f - (0 / 6371);
                    newSegement.GetComponent<LineRenderer>().SetPosition(j - 1, new Vector3(rad * cosLat * cosLon, rad * sinLat, rad * cosLat * sinLon));
                }

                newSegement.transform.localPosition = Vector3.zero;
                newSegement.transform.localRotation = Quaternion.identity;
                newSegement.transform.localScale = Vector3.one;
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
