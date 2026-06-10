using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class GateButton : MonoBehaviour
{
    public GateController gate;

    [Header("UI")]
    public TextMeshProUGUI pressEText;

    [Header("Button Visual")]
    public Transform buttonVisual;
    public float pressDepth = 0.15f;
    public float pressDuration = 0.15f;

    private bool playerNearby = false;

    private Vector3 buttonStartPosition;

    void Start()
    {
        if (pressEText != null)
        {
            pressEText.gameObject.SetActive(false);
        }

        if (buttonVisual != null)
        {
            buttonStartPosition = buttonVisual.localPosition;
        }
    }

    void Update()
    {
        if (playerNearby &&
            Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            if (gate != null)
            {
                gate.ToggleGate();

                EnemyMovement.gateOpened = gate.IsOpen;

                UpdatePromptText();
            }

            if (buttonVisual != null)
            {
                StartCoroutine(PressButtonAnimation());
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = true;

            if (pressEText != null)
            {
                pressEText.gameObject.SetActive(true);
                UpdatePromptText();
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = false;

            if (pressEText != null)
            {
                pressEText.gameObject.SetActive(false);
            }
        }
    }

    private void UpdatePromptText()
    {
        if (pressEText == null || gate == null)
            return;

        if (gate.IsOpen)
        {
            pressEText.text = "Press E to close the gate";
        }
        else
        {
            pressEText.text = "Press E to open the gate";
        }
    }

    private System.Collections.IEnumerator PressButtonAnimation()
    {
        Vector3 pressedPosition =
            buttonStartPosition - transform.forward * pressDepth;

        buttonVisual.localPosition = pressedPosition;

        yield return new WaitForSeconds(pressDuration);

        buttonVisual.localPosition = buttonStartPosition;
    }
}