using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Landfall.AI
{
    public class PlayerAPI : MonoBehaviour
    {
        public Rigidbody2D rb;
        public Transform otherPlayer;
        public LayerMask notPlayer;
        public LayerMask obsticalLayer;

        private void Awake()
        {
            
        }

        /*
        public void OnDrawGizmos()
        {
            //Debug.DrawLine(this.transform.position, this.transform.position * (Vector2.down * 1), Color.red);
            Debug.DrawRay(this.transform.position, (Vector2.down).normalized * 0.6f, Color.blue, 5f);
        }
        */

        public void Move(Vector2 direction)
        {
            rb.AddForce(direction, ForceMode2D.Force);
            //Debug.Log("Move " + direction);
        }

        public void Jump()
        {
            Debug.Log("Jump Try");
            
            if(Physics2D.Raycast(this.transform.position, Vector2.down, 0.6f, notPlayer))
            {
                rb.AddForce(Vector2.up * 2, ForceMode2D.Impulse);
                Debug.Log("Jump");
            }
        }

        public void Attack()
        {
            Debug.Log("Attack");
        }

        public void SetAimDirection(Vector2 direction)
        {
            
        }

        public Vector3 OtherPlayerPosition()
        {
            return otherPlayer.position;
        }

        public Vector3 PlayerPosition()
        {
            return base.transform.position;
        }

        public bool CanSeeOtherPlayer()
        {
            RaycastHit2D hit2d = Physics2D.Raycast(transform.position, (OtherPlayerPosition() - transform.position).normalized, Mathf.Infinity);
            if(hit2d.transform.gameObject.name == otherPlayer.gameObject.name)
            {
                return true;
            }

            return false;
        }

        public bool IsHuggingWall()
        {
            if(Physics2D.Raycast(transform.position, Vector2.left, 0.6f, obsticalLayer))
            {
                return true;
            }
            else if(Physics2D.Raycast(transform.position, Vector2.right, 0.6f, obsticalLayer))
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool GroundCheck(float overRideRange = 0.6f)
        {
            return Physics2D.Raycast(this.transform.position, Vector2.down, overRideRange, notPlayer);
        }
    }
}
