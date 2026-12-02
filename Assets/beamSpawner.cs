using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class beamSpawner : MonoBehaviour
{
    public GameObject mySphere;

    public void SpawnBeams(){
        Instantiate(mySphere);
    }
}
