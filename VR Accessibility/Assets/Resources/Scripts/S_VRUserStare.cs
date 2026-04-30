using UnityEngine;

public class S_VRUserStare : MonoBehaviour
{
    
    [SerializeField] private GameObject player;
    private Transform playerTransform;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerTransform = player.GetComponent<Transform>();
    }

    // Update is called once per frame
    void Update()
    {
        transform.LookAt(playerTransform);
    }
}
