using UnityEngine;

[System.Serializable]
public class GameState
{
    public bool hasTorch = false;
    // public bool hasCrowbar = false;
    public bool hasSewerKey = false;
    public bool hasGateKey = false;

    public bool ventilationDoorOpened = false;
    public bool sewerDoorOpened = false;

    public float health = 100.0f;
    public Vector3 spawnPoint = new Vector3(-1, 8, -3.3f);
    public Vector3 spawnLookAngles = new Vector3(0, -180, 0);

    public bool torchFlashlightIsOn = false;
    public bool isCrouching = false;
}
