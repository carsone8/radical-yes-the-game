using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CrosshairManager : MonoBehaviour
{
    [SerializeField] Texture2D defaultCrosshair; //accesed by WeaponBehavior & CanvasBehavior


    //Referencing
    private void Awake()
    {
        References.crosshairManager = this;
    }


    //Change crosshair at the beginning
    private void Start()
    {
        SwitchCrosshair(defaultCrosshair);
    }


    //Switches the cursor image to the given texture. Used by things like WeaponBehavior
    public void SwitchCrosshair(Texture2D cursorTexture)
    {
        Cursor.SetCursor(cursorTexture, Vector2.zero, CursorMode.Auto);
    }


    //Sets crosshair back to default
    public void SetToDefaultCrosshair()
    {
        Cursor.SetCursor(defaultCrosshair, Vector2.zero, CursorMode.Auto);
    }
}
