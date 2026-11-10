using System;
using CustomUtility;
using UnityEngine;
using Random = System.Random;

public sealed class SpriteMover : MonoBehaviour
{
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Vector2 movementDirection = Vector2.zero;
    [SerializeField] public float magnitude = 1f;
    [SerializeField] private float rotationSpeed = 15f;
    private BoundsCollider boundsCollider;
    private float movementSpeed = 1f;
    private static uint nrSpawned = 0;

    public Vector2 MovementDirection
    {
        get => movementDirection;
        set => movementDirection = value.normalized;
    }

    public Bounds SpriteBounds
    {
        get => spriteRenderer == null ? new Bounds().ZeroBounds() :  spriteRenderer.bounds;
    }

    public Sprite Sprite
    {
        get => spriteRenderer.sprite;
    }

    public SpriteRenderer SpriteRenderer
    {
        get => spriteRenderer;
    }

    private void Awake()
    {
        CheckReferences();
        movementDirection = movementDirection.normalized;
    }
    
    private void Update()
    {
        UpdateMovement();
        UpdateRotation();
    }

    private static void BuildSpriteMover(Vector2 position, Random rand)
    {
        string gameObjectName = $"{nameof(SpriteMover)}-Copy({nrSpawned})";
        nrSpawned++;
        GameObject go = new GameObject(gameObjectName);
        SpriteMover mover = go.AddComponent<SpriteMover>();
        mover.transform.position = position;
        mover.transform.rotation = Quaternion.identity;
        
        mover.movementDirection.RandomizeVector(Vector2.zero, Vector2.one, rand);
    }

    private void CheckReferences()
    {
        ReferenceValidator.CheckComponentForNull(ref spriteRenderer, gameObject, nameof(spriteRenderer));
        if (boundsCollider == null) boundsCollider = FindAnyObjectByType<BoundsCollider>();
    }

    public void ManuallyUpdateMovementVector(Vector2 newMovementDirection)
    {
        movementDirection = newMovementDirection;
    }

    private void UpdateMovement()
    {
        Vector3 displacement = movementDirection * (movementSpeed * Time.deltaTime * magnitude);
        gameObject.transform.position += displacement;
    }

    private void UpdateRotation()
    {
        transform.Rotate(Vector3.forward, rotationSpeed);
    }
}