using UnityEngine;

public class bulletMsanager : MonoBehaviour
{

    public GameController gameController;
    void OnCollisionEnter(Collision obj)
    {
        Debug.Log("Derribado");
        gameController.TargetHit(obj.gameObject);
    }

}
