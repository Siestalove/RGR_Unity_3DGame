using UnityEngine;
using UnityEngine.SceneManagement;

public class Portal : MonoBehaviour
{
    [Header("Portal Settings")]
    public string sceneToLoad;
    
    [Header("Visual Settings")]
    public float rotationSpeed = 50f;
    
    [Header("Audio")]
    public AudioClip portalSound;

    void Update()
    {
        transform.Rotate(0, rotationSpeed * Time.deltaTime, 0);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (!string.IsNullOrEmpty(sceneToLoad))
            {
                if (portalSound != null)
                {
                    AudioSource.PlayClipAtPoint(portalSound, transform.position);
                }
                
                SceneManager.LoadScene(sceneToLoad);
            }
            else
            {
                Debug.LogWarning("Portal: Scene name is not set!");
            }
        }
    }
}
