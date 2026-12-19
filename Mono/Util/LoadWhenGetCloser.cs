using UnityEngine;

namespace CraterGeneratorsMod.Mono.Util;

public class LoadWhenGetCloser : MonoBehaviour
{
    public float renderDistance;

    private GameObject _model;
    private void Awake()
    {
        _model = transform.GetChild(0).gameObject;
    }

    private void Update()
    {
        var offset = new Vector3(-64f, 100f, 64f);
        var cameraPos = MainCamera.camera.transform.position;
        var sqrDist = Vector3.SqrMagnitude(transform.position + offset - cameraPos);

        var shouldBeActive3 = sqrDist <= renderDistance * renderDistance;

        if (_model.activeSelf != shouldBeActive3)
        {
            _model.SetActive(shouldBeActive3);
        }
    }
}