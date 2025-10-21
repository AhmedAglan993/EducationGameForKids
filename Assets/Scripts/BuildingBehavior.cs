using UnityEngine;
public class BuildingBehavior : MonoBehaviour
{
    public static bool collided;
    public static bool Collided;
    private Animator BuildingAnim;
    void Start()
    {
        BuildingAnim = GetComponent<Animator>();
        collided = false;
        Collided = false;
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Base" || collision.gameObject.tag == "Build")
        {
            if (!collided)
            {
                Collided = true;
                Debug.Log("Collided");
                collided = true;
            }
        }
    }
}