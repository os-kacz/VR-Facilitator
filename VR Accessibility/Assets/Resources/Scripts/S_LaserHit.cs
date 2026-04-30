using UnityEngine;

public class S_LaserHit : MonoBehaviour
{
    private float timer;
    void Start()
    {
        GameObject VRUser = GameObject.FindWithTag("Player");
        transform.LookAt(VRUser.transform);
    }
    
    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= 2f)
        {
            Destroy(gameObject);
        }
    }
}
