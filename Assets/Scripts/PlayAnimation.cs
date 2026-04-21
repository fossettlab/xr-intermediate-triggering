using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayAnimation : MonoBehaviour
{
    public Animation animationToPlay;
    public bool zoomedIn;

    private void Awake()
    {
        zoomedIn = false;
    }

    public void ZoomInAnimation()
    {
        if (!zoomedIn)
        {
            print("here1");
            animationToPlay.PlayQueued("MoveToMarianas", QueueMode.PlayNow);
            //this.GetComponent<Rotator>().enabled = false;
            zoomedIn = true;
        }
        else
        {
            print("here2");
            animationToPlay.PlayQueued("MoveToWorld", QueueMode.PlayNow);
            //this.GetComponent<Rotator>().enabled = true;
            zoomedIn = false;
        }


    }

}
