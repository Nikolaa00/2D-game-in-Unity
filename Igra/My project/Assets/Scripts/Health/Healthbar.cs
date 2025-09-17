using UnityEngine;
using UnityEngine.UI;

public class Healthbar : MonoBehaviour
{
    [SerializeField]private Health playerHealth;
    [SerializeField] private Image totalhelathBar;
    [SerializeField] private Image currenthelathBar;

    private void Start()
    {
        totalhelathBar.fillAmount = playerHealth.currentHealth / 10;
    }
    private void Update()
    {
        currenthelathBar.fillAmount = playerHealth.currentHealth / 10;
        
    }
}
