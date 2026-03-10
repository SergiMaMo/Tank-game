using Photon.Pun;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpeedUp : MonoBehaviour, ICollectable
{
    public void OnCollect(TankController tank)
    {
        tank.Velocity += 2;
        PhotonNetwork.Destroy(gameObject);
    }
}
