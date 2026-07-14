using UnityEngine;

public class StatControl : MonoBehaviour
{
    public static int coinCount = 0;

    [SerializeField] GameObject textBox;

    [SerializeField] int internalCoinCount = 0;

    // Update is called once per frame
    void Update()
    {
        internalCoinCount = coinCount;
        textBox.GetComponent<TMPro.TMP_Text>().text = "" + coinCount;
    }
}
