using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
public class Tesst : MonoBehaviour
{

    public delegate void Print();
    public event Print OnConnectionFaild;
    Queue stack;
    LinkedList<string> linkedList;
    [SerializeField]
    public SortedList sortedList;
    // Use this for initialization
    public int timer;

    BitArray bitArray = new BitArray(8);
    public LinkedList<string> LinkedList
    {
        get
        {
            return linkedList;
        }

        set
        {
            linkedList = value;
        }
    }

    public SortedList SortedList
    {
        get
        {
            return sortedList;
        }

        set
        {
            sortedList = value;
        }
    }

    void Start()
    {
        stack = new Queue();
        sortedList = new SortedList();
        sortedList.Add(1, "Ahmad");
        sortedList.Add(2, "Ali");
        sortedList.Add(3, "Sameh");
        sortedList.Add(4, "Soaad");
        sortedList.Add(5, "Mohammad");
        sortedList.Add(6, 1.2f);
        byte[] a = { 60 };
        bitArray = new BitArray(a);
        for (int i = 0; i < bitArray.Count; i++)
        {
            Debug.Log(string.Format("bitArray{0}", bitArray[i]));
        }
        linkedList = new LinkedList<string>();
        linkedList.AddFirst("mm");
        linkedList.AddFirst("sksksk");
        linkedList.AddFirst("sssk");
        stack.Enqueue("ss");
        stack.Enqueue(1);
        for (int i = 0; i < sortedList.Count; i++)
        {
            Debug.Log(string.Format("Key: {0}, Value: {1}", sortedList.GetKey(i), sortedList.GetByIndex(i)));
        }

        OnConnectionFaild += WriteToScreen;
        // Debug.Log(s);
    }
    public void WriteToScreen()
    {
        {
            Debuging();
        }
    }

    private static void Debuging()
    {
        Debug.Log("no internet");
    }

    // Update is called once per frame
    void Update()
    {
        if (Application.internetReachability == NetworkReachability.NotReachable)

        {
            if (OnConnectionFaild != null)
            {
                OnConnectionFaild();
            }
        }
    }
    private void OnDisable()
    {
        OnConnectionFaild -= WriteToScreen;
    }
}
