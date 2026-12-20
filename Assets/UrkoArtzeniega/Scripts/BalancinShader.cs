using UnityEngine;

public class BalancinShader : MonoBehaviour
{
    public Renderer tablaRenderer;
    public float anguloMaximo = 25f;

    private Material mat;

    void Start()
    {
        mat = tablaRenderer.material;
    }

    void Update()
    {
        float anguloZ = transform.localEulerAngles.z;
        if (anguloZ > 180f) anguloZ -= 360f;

        float t = Mathf.Clamp01(Mathf.Abs(anguloZ) / anguloMaximo);
        mat.SetFloat("_Inclinacion", t);
    }
}