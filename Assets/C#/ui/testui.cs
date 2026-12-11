using UnityEngine;
using UnityEngine.InputSystem;

public class testui : MonoBehaviour
{
    [SerializeField] private hud hudScript;
    [SerializeField] private uimanager uiManagerScript;

    private const float MaxBattery = 60f;
    private float battery;
    private float integrity;

    private void OnEnable()
    {
        if (!hudScript || !uiManagerScript)
        {
            Debug.LogError("Assign the HUD and UI Manager in the Inspector.", this);
            enabled = false;
            return;
        }

        uiManagerScript.levelSelected.AddListener(ResetRound);
        ResetRound(uiManagerScript.CurrentLevel);
    }

    private void OnDisable()
    {
        if (uiManagerScript)
            uiManagerScript.levelSelected.RemoveListener(ResetRound);
    }

    private void ResetRound(int level)
    {
        battery = MaxBattery;
        integrity = 100f;
        hudScript.UpdateBattery(battery, MaxBattery, false);
        hudScript.UpdateIntegrity(integrity);
        hudScript.UpdateStars(0);
    }

    private void Update()
    {
        var keyboard = Keyboard.current;
        if (keyboard != null && keyboard.escapeKey.wasPressedThisFrame)
        {
            uiManagerScript.TogglePause();
            return;
        }

        if (!uiManagerScript.IsPlaying) return;

        battery = Mathf.Max(0f, battery - Time.deltaTime);
        hudScript.UpdateBattery(battery, MaxBattery, battery <= 15f);

        if (battery <= 0f)
        {
            uiManagerScript.ShowFail(false);
            return;
        }

        if (keyboard == null) return;

        if (keyboard.kKey.wasPressedThisFrame)
        {
            integrity = Mathf.Max(0f, integrity - 25f);
            hudScript.UpdateIntegrity(integrity);
            if (integrity <= 0f)
            {
                uiManagerScript.ShowFail(true);
                return;
            }
        }

        if (keyboard.vKey.wasPressedThisFrame)
        {
            uiManagerScript.PreviewWin(battery, integrity);
            return;
        }

        if (keyboard.digit1Key.wasPressedThisFrame) hudScript.UpdateStars(1);
        if (keyboard.digit2Key.wasPressedThisFrame) hudScript.UpdateStars(2);
        if (keyboard.digit3Key.wasPressedThisFrame) hudScript.UpdateStars(3);
    }
}
