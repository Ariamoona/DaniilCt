using UnityEngine;
using UnityEngine.UI;

public class HPView : MonoBehaviour
{
    public Health target;
    public Text text;

    void Update()
    {
        text.text = target.currentHP.ToString();
    }
}
