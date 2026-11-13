using UnityEngine;

public class Billboard : MonoBehaviour
{
    public void LateUpdate(){
        transform.forward = Camera.main.transform.forward;
    }

}
