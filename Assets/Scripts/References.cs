using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class References
{
    // GAME OBJECTS
    public static PlayerBehavior thePlayer;

    // MANAGERS
    public static CameraBehavior cameraManager;
    public static SFXManager soundEffectManager;
    public static CanvasManager canvasManager;
    public static LevelManager levelManager;
    public static KeybindsManager keybindsManager;
    public static List<HighScoreManager> highScoreManagers = new List<HighScoreManager>();
    public static CrosshairManager crosshairManager;

    // UI STUFF
    public static WeaponUI weaponUI;
    public static PlayerHealthUI playerHealthUI;
    public static PlayerSlideUI playerSlideUI;

    //LEVEL STATS
    public static LevelTimerBehavior levelTimer;
    
}
