using System;
using CustomUtility;
using CustomUtility.CopyComponent;
using UnityEngine;
using Random = System.Random;

public sealed class SpriteMover : MonoBehaviour , ICustomCopy<SpriteMover>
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

    private static void BuildSpriteMover(Vector2 position, Random rand, uint movementMagnitude = 0)
    {
        string gameObjectName = $"{nameof(SpriteMover)}-Copy({nrSpawned})";
        nrSpawned++;
        GameObject go = new GameObject(gameObjectName);
        SpriteMover mover = go.AddComponent<SpriteMover>();
        mover.transform.position = position;
        mover.transform.rotation = Quaternion.identity;
        mover.movementDirection.RandomizeVector(Vector2.zero, Vector2.one, rand);
        if (movementMagnitude <= 0) mover.magnitude = rand.Next(0, 5);
        else mover.magnitude = Mathf.Min(movementMagnitude, ushort.MaxValue);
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

    public void CopyComponent(SpriteMover target)
    {
        target.boundsCollider = this.boundsCollider;
        target.magnitude = this.magnitude;
        target.MovementDirection = this.movementDirection;
        target.movementSpeed = this.movementSpeed;
        target.rotationSpeed = this.rotationSpeed;
        target.spriteRenderer = this.spriteRenderer;
    }
}