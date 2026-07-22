using System.Collections;
using UnityEngine;

public class Coin : MonoBehaviour
{
    [SerializeField] bool collectedCoin = false;
    [SerializeField] AudioSource coinDing;

    void Update()
    {
        transform.Rotate(0,2,0, Space.World);
        if (collectedCoin)
        {
            transform.Translate(Vector3.up * Time.deltaTime * 6, Space.World);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        collectedCoin = true;
        StatControl.coinCount += 1;
        coinDing.Play();
        this.gameObject.GetComponent<Animator>().Play("Shrink");
        StartCoroutine(DeleteCoin());
    }

    IEnumerator DeleteCoin()
    {
        yield return new WaitForSeconds(0.5f);
        this.gameObject.SetActive(false);
    }
}
