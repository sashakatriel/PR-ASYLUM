using UnityEngine;

[System.Serializable]
public class GameState
{
    public bool hasTorch = false;
    public bool hasCrowbar = false;

    public float health = 100.0f;
    public Vector3 spawnPoint = new Vector3(0, 0, 0);
    public Vector3 spawnRotation = new Vector3(0, 0, 0);

    public bool torchFlashlightIsOn = false;
    public bool isCrouching = false;

}
