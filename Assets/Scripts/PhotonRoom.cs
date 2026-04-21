using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using JetBrains.Annotations;
using UnityEngine;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine.UI;
using TMPro;

public class PhotonRoom : MonoBehaviourPunCallbacks, IInRoomCallbacks
{

    public static PhotonRoom room;
    public PhotonView PV;
    public bool isRoomLoaded;
    public bool isRoomFull;

    private Player[] photonPlayers;
    public int playersInRoom;
    public int myNumberInRoom;


    public static event Action OnJoinedRoomEvent;

    public GameObject Tableprefab;
    public GameObject ModulePrefab;

    public GameObject PlayButton;
    public GameObject AnimationButton;
    

    private GameObject table;
    private GameObject module;

    //private string prefabName = "Rocket Launcher_Complete Variant";
    private string assetLoaderName = "CatalogCenter";
    private string assetSliderName = "Slider";


    private Vector3 ModuleLocations = new Vector3(0,0,0);
    

    private object[] customInitData;


    void Awake()
    {
        if (PhotonRoom.room == null)
        {
            PhotonRoom.room = this;
        }
        else
        {
            if (PhotonRoom.room != this)
            {
                Destroy(PhotonRoom.room.gameObject);
                PhotonRoom.room = this;
            }
        }
        DontDestroyOnLoad(this.gameObject);
    }

    public override void OnEnable()
    {
        base.OnEnable();
        PhotonNetwork.AddCallbackTarget(this);
    }

    public override void OnDisable()
    {
        base.OnDisable();
        PhotonNetwork.RemoveCallbackTarget(this);
    }

    // Use this for initialization
	void Start ()
	{
	   PV = GetComponent<PhotonView>();
	}

    public override void OnJoinedRoom()
    {
        base.OnJoinedRoom();
        
        photonPlayers = PhotonNetwork.PlayerList;
        playersInRoom = photonPlayers.Length;
        myNumberInRoom = playersInRoom;
        PhotonNetwork.NickName = myNumberInRoom.ToString();

        StartGame();
    }

    public override void OnPlayerEnteredRoom(Player newPlayer)
    {
        base.OnPlayerEnteredRoom(newPlayer);
        photonPlayers = PhotonNetwork.PlayerList;
        playersInRoom++;
        //CreatPlayer();
    }

    void CreatePlayer()
    {
       GameObject player = PhotonNetwork.Instantiate(Path.Combine("Prefabs", "PhotonUser"), Vector3.zero, Quaternion.identity);
       player.transform.parent = Camera.main.transform;
    }

    void StartGame()
    {

        
        CreatePlayer();

        if (!PhotonNetwork.IsMasterClient)
        {
            return;
        }

        //CreateInteractableObjects();
    }

    
    public void CreateInteractableObjects()
    {
        //customInitData = new object[4];
        //customInitData[0] = storageAccountName;
        //customInitData[1] = containerName;
        //customInitData[2] = prefabName;
        //customInitData[3] = bundleName;

        GameObject sliderObject = PhotonNetwork.Instantiate(Path.Combine("Prefabs", assetSliderName),Vector3.zero,Quaternion.identity, 0);
        //sliderObject.transform.parent = GameObject.Find("UIPanel").transform;


        GameObject gObject =
            PhotonNetwork.Instantiate(Path.Combine("Prefabs", assetLoaderName), new Vector3(-0.18855f, 0.4199426f, 0.1263523f), Quaternion.identity, 0, customInitData);

        //AnimationButton.GetComponent<Button>().onClick.AddListener(gObject.GetComponent<PlayAnimation>().ZoomInAnimation);
        //PlayButton.GetComponent<Button>().onClick.AddListener(gObject.GetComponentInChildren<PlotEQsFromFile>().PlayEarthquakeSequence);

        //GameObject.FindGameObjectWithTag("UISlider").GetComponent<Slider>().onValueChanged.AddListener(gObject.GetComponentInChildren<PlotEQsFromFile>().SlideEarthquakeSequence);

        //gObject.GetComponentInChildren<PlotEQsFromFile>().timeText = GameObject.FindGameObjectWithTag("TimeText").GetComponent<TextMeshProUGUI>();
        //gObject.GetComponentInChildren<PlotEQsFromFile>().UISlider = GameObject.FindGameObjectWithTag("UISlider").GetComponent<Slider>();


        //object[] initData = gObject.GetPhotonView().InstantiationData;

        //gObject.GetComponent<FetchAssetBundle>().storageAccountName = initData[0].ToString();
        //gObject.GetComponent<FetchAssetBundle>().containerName = initData[1].ToString();
        //gObject.GetComponent<FetchAssetBundle>().prefabName = initData[2].ToString();
        //gObject.GetComponent<FetchAssetBundle>().bundleName = initData[3].ToString();
        //gObject.transform.parent = TableAnchor.instance.transform;
        //gObject.transform.localPosition = ModuleLocations;
        //gObject.name = "AssetBundleLoader_" + initData[2];
    }

    public void DestroyInteractableObjects(string prefabName)
    {
        if (PhotonNetwork.IsMasterClient)
        {
            GameObject gObject = GameObject.Find("AssetBundleLoader_" + prefabName);
            PhotonNetwork.Destroy(gObject);
        }
    }


    //private void CreateMainLunarModule()
    //{
    //    module = PhotonNetwork.Instantiate(Path.Combine("Prefabs", prefabName), Vector3.zero, Quaternion.identity);
    //    PV.RPC("Rpc_SetModuleParent", RpcTarget.AllBuffered);
    //}

    [PunRPC]
    void Rpc_SetModuleParent()
    {
        Debug.Log("Rpc_SetModuleParent- RPC Called");
        module.transform.parent = TableAnchor.instance.transform;
        module.transform.localPosition = new Vector3(-0.5f, -0.5f, 2.5f);
    }
}
