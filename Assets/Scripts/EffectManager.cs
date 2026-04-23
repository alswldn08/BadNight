using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum FX_TYPE
{
    DAMAGE_FONT
}

public class EffectManager : MonoBehaviour
{
    public static EffectManager i;

    [SerializeField] GameObject[] fxs;      //이펙트 담아둘 배열

    private void Awake()
    {
        i = this;
    }

    public void CreateFx(FX_TYPE type, Vector3 pos, int dmg = 0)
    {
        GameObject fx = Instantiate(fxs[(int)type], pos, default);
        fx.GetComponentInChildren<TextMesh>().text = "-" + dmg;

        Destroy(fx,1);
    }
}
