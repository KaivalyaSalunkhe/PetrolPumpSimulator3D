using UnityEngine;
public class FuelNozzle : MonoBehaviour
{
    Transform tip, hose, holder;
    public void Build()
    {
        holder = transform;
        tip = GameManager.Part(PrimitiveType.Cube, null, Vector3.zero, new Vector3(.15f, .15f, .4f), Color.black).transform;
        hose = GameManager.Part(PrimitiveType.Cylinder, null, Vector3.zero, Vector3.one, Color.black).transform;
        Return();
    }
    public void Attach(Transform parent, Vector3 local) { tip.SetParent(parent); tip.localPosition = local; tip.localRotation = Quaternion.identity; }
    public void Return() => Attach(holder, new Vector3(.55f, 1.1f, 0));
    void LateUpdate()
    {
        Vector3 a = holder.position + Vector3.up * 1.5f, d = tip.position - a;
        hose.position = a + d / 2; hose.up = d;
        hose.localScale = new Vector3(.06f, d.magnitude / 2, .06f);
    }
}
