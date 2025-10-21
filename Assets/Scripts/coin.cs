using UnityEngine;
using System.Collections;
using System.Collections.Generic;


public class coin : MonoBehaviour
{
    public GameObject CoinExplosion1;
    public GameObject CoinExplosion2;
    public List<GameObject> ActiveCoinExplosion;

    private AudioSource audioSource;
    void Start()
    {
        ActiveCoinExplosion = new List<GameObject>();
        audioSource = GetComponent<AudioSource>();
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        GameObject go;
        if (audioSource)
            audioSource.Play();
        if (gameObject.tag == "SmallCoins")
        {
            go = (GameObject)Instantiate(CoinExplosion1, transform.position, Quaternion.identity);
            ActiveCoinExplosion.Add(go);
            StartCoroutine(WaitForDestroying(go));
        }
        else if (gameObject.tag == "BigCoins")
        {

            go = (GameObject)Instantiate(CoinExplosion2, transform.position, Quaternion.identity);
            ActiveCoinExplosion.Add(go);
            StartCoroutine(WaitForDestroying(go));
        }
        gameObject.GetComponent<Renderer>().enabled = false;
        Destroy(gameObject, 1);
    }
    public IEnumerator WaitForDestroying(GameObject go)
    {
        yield return new WaitForSeconds(.18f);
        Destroy(go);
        Debug.Log("Destroyed");
    }
    private void FixedUpdate()
    {
        if (gameObject.tag == "BigCoins")
        {
            gameObject.transform.Rotate(0, 120 * Time.deltaTime, 0);
        }
    }
}
