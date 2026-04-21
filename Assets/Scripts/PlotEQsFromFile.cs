using Microsoft.MixedReality.Toolkit.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlotEQsFromFile : MonoBehaviour
{
    public TextAsset eqFile;
    public GameObject earthquakeMarker;
#if UNITY_IOS
    public TextMeshProUGUI timeText;
#elif UNITY_WSA
    public TextMeshPro timeText;
#endif
    public Material mainEvents;
    public Material eventMaterial;

    public AudioClip mag0;
    public AudioClip mag1;
    public AudioClip mag2;
    public AudioClip mag3;
    public AudioClip mag4;
    public AudioClip mag5;
    public AudioClip mag6;
    public AudioClip mag7;
    public AudioClip mag8;
    public List<GameObject> earthquakeMarkers = new List<GameObject>();
    public List<EarthquakeObject> earthquakeObjects = new List<EarthquakeObject>();
    DateTime startTime = DateTime.Parse("4/9/2012");
    DateTime endTime = DateTime.Parse("4/14/2012");
    DateTime dateCounter;
    bool playSequence;
#if UNITY_IOS
    public Slider UISlider;
#elif UNITY_WSA
    public PinchSlider UISlider;
#endif

    private void Awake()
    {

#if UNITY_IOS
        GameObject.FindGameObjectWithTag("AnimationButton").GetComponent<Button>().onClick.AddListener(this.gameObject.GetComponentInParent<PlayAnimation>().ZoomInAnimation);

        GameObject.FindGameObjectWithTag("PlayButton").GetComponent<Button>().onClick.AddListener(PlayEarthquakeSequence);
        GameObject.FindGameObjectWithTag("UISlider").GetComponent<Slider>().onValueChanged.AddListener(SlideEarthquakeSequence);
        timeText = GameObject.FindGameObjectWithTag("TimeText").GetComponent<TextMeshProUGUI>();
        UISlider = GameObject.FindGameObjectWithTag("UISlider").GetComponent<Slider>();
#endif
        GameObject.FindGameObjectWithTag("PlayButton").GetComponent<Interactable>().OnClick.AddListener(PlayEarthquakeSequence);
        GameObject.FindGameObjectWithTag("UISlider").GetComponent<PinchSlider>().OnValueUpdated.AddListener(SlideEarthquakeSequenceHoloLens);

        timeText = GameObject.FindGameObjectWithTag("TimeText").GetComponent<TextMeshPro>();
        UISlider = GameObject.FindGameObjectWithTag("UISlider").GetComponent<PinchSlider>();

        this.transform.parent.transform.parent.transform.parent = TableAnchor.instance.transform;
    }

    // Start is called before the first frame update
    void Start()
    {
        playSequence = false;
        string[] catalogData = eqFile.text.Split("\n"[0]);

        for (int i = 1; i < catalogData.Length; i++)
        {
            string[] eventData = catalogData[i].Split(","[0]);
            DateTime ot = DateTime.Parse(eventData[2] + "-" + eventData[3] + "-" + eventData[4] + " " + eventData[8]);
            float lat = float.Parse(eventData[9]);
            float lon = float.Parse(eventData[10]);
            float dep = float.Parse(eventData[11]);
            float mag = float.Parse(eventData[14]);

            float cosLat = Mathf.Cos(lat * Mathf.Deg2Rad);
            float cosLon = Mathf.Cos(lon * Mathf.Deg2Rad);
            float sinLat = Mathf.Sin(lat * Mathf.Deg2Rad);
            float sinLon = Mathf.Sin(lon * Mathf.Deg2Rad);
            float rad = 0.99f - (dep / 6371);


            GameObject eventSphere = Instantiate(earthquakeMarker);//GameObject.CreatePrimitive(PrimitiveType.Sphere);
            eventSphere.transform.parent = this.transform;
            eventSphere.transform.localPosition = new Vector3(rad * cosLat * cosLon, rad * sinLat, rad * cosLat * sinLon);
            eventSphere.transform.localScale = new Vector3(Mathf.Exp(mag / 1.5f) * 0.0001f, Mathf.Exp(mag / 1.5f) * 0.0001f, Mathf.Exp(mag / 1.5f) * 0.0001f);

            eventSphere.tag = "Player";
            eventSphere.name = ot.ToString();

            Renderer rend = eventSphere.GetComponent<Renderer>();
            rend.material.SetFloat("_Mode", 2);

            if (i < 3)
            {
                rend.material = mainEvents;
            }
            else
            {
                rend.material = eventMaterial;
            }

            rend.receiveShadows = false;
            rend.shadowCastingMode = 0;

            EarthquakeObject newEarthquakeObject = new EarthquakeObject();
            newEarthquakeObject.lat = lat;
            newEarthquakeObject.lon = lon;
            newEarthquakeObject.mag = mag;
            newEarthquakeObject.dep = dep;
            newEarthquakeObject.origin = ot;

            earthquakeObjects.Add(newEarthquakeObject);
            earthquakeMarkers.Add(eventSphere);

            eventSphere.GetComponent<AudioSource>().clip = CheckMag(mag);
        }

    }

    // Update is called once per frame
    void Update()
    {
        if (playSequence)
        {
            float distCovered = (Time.time - playStart) * 1;
            float fractionOfJourney = distCovered / playLength;
#if UNITY_IOS
            UISlider.value = Mathf.Lerp(0, 1, fractionOfJourney);
#elif UNITY_WSA
            UISlider.SliderValue = Mathf.Lerp(0, 1, fractionOfJourney);
#endif

            if (fractionOfJourney >= 1)
            {
                playSequence = false;
            }
        }
    }

    public void SlideEarthquakeSequence(float value)
    {
        float sliderValue = value;
        long serialStart = startTime.ToFileTimeUtc();
        long serialEnd = endTime.ToFileTimeUtc();
        float normSliderTime = (float)(serialEnd - serialStart) * sliderValue;


        //print(DateTime.FromFileTimeUtc().ToString());


        DateTime sliderTime = DateTime.FromFileTimeUtc((long)normSliderTime + serialStart);
        timeText.text = sliderTime.ToString();

        for (int i = 0; i < earthquakeObjects.Count; i++)
        {
            if (earthquakeObjects[i].origin < sliderTime)
            {
                if (!earthquakeMarkers[i].GetComponent<Renderer>().enabled)
                {
                    earthquakeMarkers[i].GetComponent<Renderer>().enabled = true;
                    earthquakeMarkers[i].GetComponent<AudioSource>().Play();
                }
            }
            else
            {
                earthquakeMarkers[i].GetComponent<Renderer>().enabled = false;
            }
        }

    }

    public void SlideEarthquakeSequenceHoloLens(SliderEventData eData)
    {
        float sliderValue = eData.NewValue;
        long serialStart = startTime.ToFileTimeUtc();
        long serialEnd = endTime.ToFileTimeUtc();
        float normSliderTime = (float)(serialEnd - serialStart) * sliderValue;


        //print(DateTime.FromFileTimeUtc().ToString());


        DateTime sliderTime = DateTime.FromFileTimeUtc((long)normSliderTime + serialStart);
        timeText.text = sliderTime.ToString();

        for (int i = 0; i < earthquakeObjects.Count; i++)
        {
            if (earthquakeObjects[i].origin < sliderTime)
            {
                if (!earthquakeMarkers[i].GetComponent<Renderer>().enabled)
                {
                    earthquakeMarkers[i].GetComponent<Renderer>().enabled = true;
                    earthquakeMarkers[i].GetComponent<AudioSource>().Play();
                }
            }
            else
            {
                earthquakeMarkers[i].GetComponent<Renderer>().enabled = false;
            }
        }

    }

    float playStart;
    float playLength;
    public void PlayEarthquakeSequence()
    {
        playStart = Time.time;
        playLength = 20;
        playSequence = true;
    }


    private AudioClip CheckMag(float mag)
    {

        if (mag >= 1 && mag < 2)
        {
            return mag1;
        }
        if (mag >= 2 && mag < 3)
        {
            return mag2;
        }
        if (mag >= 3 && mag < 4)
        {
            return mag3;
        }
        if (mag >= 4 && mag < 5)
        {
            return mag4;
        }
        if (mag >= 5 && mag < 6)
        {
            return mag5;
        }
        if (mag >= 6 && mag < 7)
        {
            return mag6;
        }
        if (mag >= 7 && mag < 8)
        {
            return mag7;
        }
        if (mag >= 8 && mag < 9)
        {
            return mag8;
        }
        else
        {
            return mag0;
        }

    }

}

public class EarthquakeObject
{
    public float lat;
    public float lon;
    public float dep;
    public float mag;
    public DateTime origin;
}