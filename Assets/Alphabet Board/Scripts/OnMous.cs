using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;
public class OnMous : MonoBehaviour {
    public AudioClip cheeringSound;
   public GameObject explosion;
    public AudioClip explosionSound;
    public int x;
    public int y; 
    
    void Awake()
    {
        if (cheeringSound != null)
            AudioSource.PlayClipAtPoint(cheeringSound, Vector3.zero, 8);//play the cheering sound effect

    }
    void Start()
    {

        Vector2 speed;
        speed.x = x;
        speed.y = y;
        gameObject.GetComponent<Rigidbody2D>().AddForce(speed);
        Invoke("LoadMenu", 7);

        }
    void OnMouseDown()
    {
        Destroy(gameObject);
        Instantiate(explosion, new Vector3(transform.position.x, transform.position.y, transform.position.z), Quaternion.identity);
        if (explosionSound != null)
            AudioSource.PlayClipAtPoint(explosionSound, Vector3.zero, 8);//play the cheering sound effect
        
    }
    public void LoadMenu()
    {
        SceneManager.LoadScene("Menu");
        WritingHandler.currentFalseLetterIndex = 0;
        WritingHandler.currentHintIndex = 0;
        WritingHandler.currentLetterHintIndex = 0;
        WritingHandler.currentLetterHintIndex = 0;
    }
    }     
    