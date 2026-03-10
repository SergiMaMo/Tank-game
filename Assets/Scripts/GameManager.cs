using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using Photon.Pun;
public class GameManager : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        int actorNumber = PhotonNetwork.LocalPlayer.ActorNumber;
        switch (actorNumber)
        {
            case 1:
                PhotonNetwork.Instantiate("Tank", new Vector3(-4f, 0, 0), Quaternion.identity);// Jugador 1
                break;
            case 2:
                PhotonNetwork.Instantiate("Tank 1", new Vector3(4, 0, 0), Quaternion.identity);// Jugador 2
                break; 
        }
        
            
    }

}
