using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class BombBehavior : BulletBehavior
{
    [SerializeField] float rotationSpeed;
    [SerializeField] GameObject explosionPrefab;
    
    protected override void Update()
    {
        base.Update();
        transform.Rotate(0, 0, rotationSpeed);
    }

    protected override void OnCollisionEnter2D(Collision2D collision)
    {
        Instantiate(explosionPrefab, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }
}
