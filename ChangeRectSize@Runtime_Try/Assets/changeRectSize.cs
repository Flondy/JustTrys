using UnityEngine;
using System.Collections;

public class changeRectSize : MonoBehaviour
{
    public GameObject changingImage;

    public float erhöheHöheUm = 50;

    public void erhöheImageHeight()
    {
        functionsFromStackOvFlow.SetHeight(changingImage.GetComponent<RectTransform>(), changingImage.GetComponent<RectTransform>().rect.height + erhöheHöheUm);
    }
}
