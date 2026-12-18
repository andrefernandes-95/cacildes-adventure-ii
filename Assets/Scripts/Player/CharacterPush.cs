using UnityEngine;

namespace AF
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class CharacterPush : MonoBehaviour
    {
        [SerializeField] PushModule pushModule;
        [SerializeField, Min(0f)] float pushSpeed = 2f;

        void OnControllerColliderHit(ControllerColliderHit hit)
        {
            if (pushModule != null && pushModule.IsGrabbing)
            {
                return;
            }

            Rigidbody body = hit.collider.attachedRigidbody;
            if (body == null)
            {
                return;
            }

            if (body.isKinematic)
            {
                return;
            }

            // Don't push objects in which we are supporting ourselves
            if (hit.normal.y > 0.5f)
            {
                return;
            }

            Vector3 direction = new(hit.moveDirection.x, 0f, hit.moveDirection.z);

            Vector3 velocity = direction * pushSpeed;
            velocity.y = body.linearVelocity.y;
            body.linearVelocity = velocity;
        }
    }
}