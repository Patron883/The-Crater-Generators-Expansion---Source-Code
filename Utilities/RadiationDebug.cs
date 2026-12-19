using UnityEngine;

public class RadiationDebug : MonoBehaviour
{
    private PlayerDistanceTracker tracker;

    private void Start()
    {
        tracker = GetComponent<PlayerDistanceTracker>();
        InvokeRepeating(nameof(CheckDistance), 0f, 0.5f);
    }

    private void CheckDistance()
    {
        Debug.Log(
            $"[Radiation Debug]\n" +
            $"Distance: {tracker.distanceToPlayer}\n" +
            $"MaxDistance: {tracker.maxDistance}\n" +
            $"PlayerNearby: {tracker.playerNearby}\n" +
            $"Player: {Player.main.transform.position}\n" +
            $"Trigger: {transform.position}"
        );
    }
}