using Photon.Pun;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    private Coroutine corutina;
    // Start is called before the first frame update
    void Start()
    {
        corutina = StartCoroutine(SpawnPowerUp());
    }

    private IEnumerator SpawnPowerUp()
    {
        do
        {
            PhotonNetwork.Instantiate("SpeedUpPU", new Vector3(Random.Range(11,-11), Random.Range(5.5f, -5.5f), 0), Quaternion.identity);
            yield return new WaitForSeconds(5f);
        }
        while (true) ;
    }
    private void OnDestroy()
    {
        StopCoroutine(corutina);
    }
}
