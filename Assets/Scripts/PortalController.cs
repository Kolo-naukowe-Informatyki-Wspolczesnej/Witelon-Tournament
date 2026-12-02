using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PortalController : MonoBehaviour
{
    public string portalTag;

    public float teleportCooldown = 0.5f;

    private static float nextTeleportTime = 0f;

    private void OnTriggerEnter2D(Collider2D collision)
    {

        if (collision.CompareTag("PlayerMovePoint"))
        {

            if (Time.time < nextTeleportTime)
            {
                return;
            }

            GameObject[] portals = GameObject.FindGameObjectsWithTag(portalTag);
            GameObject connectedPortal = null;

            foreach (GameObject portal in portals)
            {
                if (portal != gameObject)
                {
                    connectedPortal = portal;
                    break;
                }
            }

            nextTeleportTime = Time.time + teleportCooldown;
            collision.transform.position = connectedPortal.transform.position;

        }
    }
}
