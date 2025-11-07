using Unity.Netcode;
using UnityEngine;

public class RedBoxParticleEffect : NetworkBehaviour
{
    public GameObject redBoxPrefab; // Reference to the red box prefab
    public int numberOfBoxes = 150; // Number of boxes to instantiate
    public float speed = 10f;         // Speed of the boxes
    public float lifespan = 1f;      // How long before they disappear
    private bool runEffects = true;//toggle bool for particle effects
    [ServerRpc(RequireOwnership = false)]
    public void DamageParticleEffectServerRpc(Vector3 targetLocation)
    {
        if(!runEffects){ return; }
        DamageParticleEffectClientRpc(targetLocation);
    }
    [ClientRpc]
    public void DamageParticleEffectClientRpc(Vector3 targetLocation)
    {
        Debug.Log(targetLocation + " is the location passed to the client and we are the host = " + IsHost);
        for (int i = 0; i < numberOfBoxes; i++)
        {
            SpawnRedBox(targetLocation);
        }
    }
    
    void SpawnRedBox(Vector3 targetLocation)
    {
        // Instantiate the red box at the center (origin)
        // GameObject box = Instantiate(redBoxPrefab, new Vector3(0,5,0), Quaternion.identity);
        GameObject box = Instantiate(redBoxPrefab, targetLocation + new Vector3(Random.Range(-1f, 1f), Random.Range(-1f, 1f), Random.Range(-1f, 1f)), Quaternion.identity);
        // Debug.Log(box + "was instantiated as it should");
        // Get a random direction on the X and Z axes
        Vector3 randomDirection = new Vector3(Random.Range(-1f, 1f), Random.Range(-1f, 1f), Random.Range(-1f, 1f)).normalized;

        // Set the box's movement speed and direction
        box.GetComponent<Rigidbody>().linearVelocity = randomDirection * speed;

        // Start the coroutine to destroy the box after its lifespan
        StartCoroutine(DestroyBoxAfterTime(box, lifespan, targetLocation));
    }

    private System.Collections.IEnumerator DestroyBoxAfterTime(GameObject box, float time, Vector3 origin)
    {
        float t = 0f;
        while (t < time)
        {
            // Check if the box is within 2 units of the origin
            if (Vector3.Distance(box.transform.position, origin) >= 10f)
            {
                Destroy(box);
                break;
            }
            t += .1f;
            yield return new WaitForSeconds(.1f);
        }
        Destroy(box);

        
    }
}
