using UnityEngine;

namespace CraterGeneratorsMod.Mono.Util;

public class UnloadInDistance : MonoBehaviour
{
    public float renderDistance;

    private GameObject _model;
    private void Awake()
    {
        _model = transform.GetChild(0).gameObject;
    }

    private void Update()
    {
        _model.SetActive(Vector3.SqrMagnitude(
                                  transform.position + new Vector3(-64, 100, 64) - MainCamera.camera.transform.position)
                              > renderDistance * renderDistance);
    }
}