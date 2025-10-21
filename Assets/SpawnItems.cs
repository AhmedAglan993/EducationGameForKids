using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnItems : MonoBehaviour
{
    public GameObject ItemPrefabe;
    GameObject go;
    // Use this for initialization
    void Start()
    {
        float posx = transform.position.x - .5f;
        float posz = -5;
        if (PizzaCounterManager.THIS.Ten)
        {
            for (int i = 0; i < 10; i++)
            {
                ItemPrefabe.GetComponent<Items>().itemId += 1;

                posx += .09f;
                posz += .25f;
                go = Instantiate(ItemPrefabe, new Vector3(posx, transform.position.y + .6f, posz), Quaternion.identity);
                go.transform.SetParent(transform, true);

            }

        }
        else
        {
            for (int i = 0; i < 5; i++)
            {
                ItemPrefabe.GetComponent<Items>().itemId += 1;

                posx += .25f;
                posz += .25f;
                go = Instantiate(ItemPrefabe, new Vector3(posx, transform.position.y + .6f, posz), Quaternion.identity);
                go.transform.SetParent(transform, true);

            }

        }

    }

    // Update is called once per frame
    void Update()
    {

    }
}
