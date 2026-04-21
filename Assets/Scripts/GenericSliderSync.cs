using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;
using UnityEngine.UI;
using Microsoft.MixedReality.Toolkit.UI;

public class GenericSliderSync : MonoBehaviourPun, IPunObservable
{
    public bool User;
    private PhotonView PV;
    float sliderValue;
    private float networkSliderValue;

    void Awake()
    {
#if UNITY_IOS
        
        this.transform.SetParent(GameObject.Find("UIPanel").GetComponent<Transform>(), false);
        this.transform.localPosition = new Vector3(0, -212, 0);
#elif UNITY_WSA
        this.transform.SetParent(GameObject.Find("UIPanel").GetComponent<Transform>(), false);
        this.transform.localPosition = new Vector3(0, -0.081f, 1);
        
#endif

    }


    // Start is called before the first frame update
    void Start()
    {
        

        PV = GetComponent<PhotonView>();
        if (!PV.IsMine)
        {
            this.transform.SetParent(GameObject.Find("UIPanel").GetComponent<Transform>(), false);
        }
        else if (PV.IsMine && User)
        {
            this.transform.SetParent(GameObject.Find("UIPanel").GetComponent<Transform>(), false);
            GenericNetworkManager.instance.localUser = PV;
        }
    }

    public void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
    {
    //    if (stream.IsWriting)
    //    {
    //        stream.SendNext(sliderValue);
    //    }
    //    else
    //    {
    //        networkSliderValue = (float)stream.ReceiveNext();
    //    }


        if (stream.IsWriting)
        {
#if UNITY_IOS
            if (PV.IsMine && User)
            {
                stream.SendNext(GetComponent<Slider>().value);
            }
            else
            {
                stream.SendNext(GetComponent<Slider>().value);
            }
#elif UNITY_WSA
            if (PV.IsMine && User)
            {
                stream.SendNext(GetComponent<PinchSlider>().SliderValue);
            }
            else
            {
                stream.SendNext(GetComponent<PinchSlider>().SliderValue);
            }
#endif

        }
        else
        {
            networkSliderValue = (float)stream.ReceiveNext();
        }
    }



    void FixedUpdate()
    {
        //if (!PV.IsMine)
        //{
        //    sliderValue = networkSliderValue;
        //}

        if (!PV.IsMine)
        {
#if UNITY_IOS
            GetComponent<Slider>().value = networkSliderValue;
#elif UNITY_WSA
            GetComponent<PinchSlider>().SliderValue = networkSliderValue;
#endif
        }

        if (PV.IsMine && User)
        {
#if UNITY_IOS
            GetComponent<Slider>().value = this.GetComponent<Slider>().value;
#elif UNITY_WSA
            GetComponent<PinchSlider>().SliderValue = this.GetComponent<PinchSlider>().SliderValue;
#endif
        }

    }
}
