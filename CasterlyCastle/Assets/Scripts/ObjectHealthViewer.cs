using UnityEngine;
using TMPro;

public class ObjectHealthViewer : MonoBehaviour
{
    public TextMeshProUGUI healthText;

    public string objectName = "Object";

    public GateHealth gateHealth;
    public TargetHealth targetHealth;

    private bool playerNearby = false;

    void Start()
    {
        Hide();
    }

    void Update()
    {
        if (!playerNearby)
            return;

        UpdateText();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = true;
            Show();
            UpdateText();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = false;
            Hide();
        }
    }

    private void Show()
    {
        if (healthText != null)
            healthText.gameObject.SetActive(true);
    }

    private void Hide()
    {
        if (healthText != null)
            healthText.gameObject.SetActive(false);
    }

    private void UpdateText()
    {
        if (healthText == null)
            return;

        if (gateHealth != null)
        {
            healthText.text =
                objectName + " HP: " +
                Mathf.Max(0, gateHealth.CurrentHealth);
            return;
        }

        if (targetHealth != null)
        {
            healthText.text =
                objectName + " HP: " +
                Mathf.Max(0, Mathf.CeilToInt(targetHealth.health));
        }
    }
}