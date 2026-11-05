namespace DefaultNamespace
{
    public struct CollisionPairs
    {
        private CustomBoundsCollider2D collider1;
        private CustomBoundsCollider2D collider2;

        public CollisionPairs(CustomBoundsCollider2D collider1, CustomBoundsCollider2D collider2)
        {
            this.collider1 = collider1;
            this.collider2 = collider2;
        }
        
    }
}