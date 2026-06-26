using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class TestTargetBehavior : MonoBehaviour
{
    TMP_Text targetText;
    [SerializeField] HealthSystem targetHealthSystem;

    private void Start()
    {
        targetText = GetComponent<TMP_Text>();
    }

    private void Update()
    {
        targetText.text = targetHealthSystem.GetCurrentHealth().ToString();
    }
}
