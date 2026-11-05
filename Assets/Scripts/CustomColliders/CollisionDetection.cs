using System.Collections.Generic;
using DefaultNamespace;

public class CollisionDetection
{
    private static CollisionDetection instance = null;
    private List<CollisionPairs> colliderPairs = null;
    public static CollisionDetection Instance
    {
        get
        {
            instance ??= new CollisionDetection();
            return instance;
        }
    }

    private CollisionDetection()
    {
        instance = new CollisionDetection();
        colliderPairs = new List<CollisionPairs>();
    }

    public void ReserveSpace(int spaceToReserve)
    {
        if (spaceToReserve <= colliderPairs.Count) return;
        List<CollisionPairs> newPairs = new List<CollisionPairs>(spaceToReserve);
        colliderPairs.AddRange(newPairs);
    }

    public void CheckCollision(CollisionPairs[] pairs)
    {
        int length = pairs.Length;
        for (int i = 0; i < length; i++)
        {
            
        }
    }
}