using System;
using System.Collections;
using UnityEngine;

namespace CraterGeneratorsMod.Mono.StoryContent
{
    public class GeneratorsWaypointSetter : MonoBehaviour
    {
        private IEnumerator Start()
        {
            yield return null;
            Beacon beacon = base.GetComponent<Beacon>();
            beacon.beaconLabel.SetLabel(this.beaconLabel);
            beacon.beaconLabel.pingInstance.SetType(PingType.Signal);
            beacon.gameObject.transform.GetChild(0).gameObject.SetActive(false);
            UnityEngine.Object.Destroy(beacon.gameObject.GetComponent<Pickupable>());
            yield break;
        }

        public string beaconLabel;
    }
}
