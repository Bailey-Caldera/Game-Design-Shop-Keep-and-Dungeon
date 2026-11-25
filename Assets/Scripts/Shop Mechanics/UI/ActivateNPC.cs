using UnityEngine;

public class ActivateNPC : MonoBehaviour
{
    private void OnEnable()
    {
        RunningShop.OnNoNPC += NPCOff;
    }

    private void OnDisable()
    {
        RunningShop.OnNoNPC -= NPCOff;
    }

    private void NPCOn()
    {
        transform.GetChild(0).gameObject.SetActive(true);
    }

    private void NPCOff()
    {
        transform.GetChild(0).gameObject.SetActive(false);
    }
}
