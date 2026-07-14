using UnityEngine;

public class CamFollowPlayer : MonoBehaviour
{
    [SerializeField] float moveSpeed = 4f;


    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector3.forward * Time.deltaTime * moveSpeed, Space.World);
    }
}
