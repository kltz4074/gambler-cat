using UnityEngine;

public static class GamblersUtility
{
    public static bool IsInMask(LayerMask mask, int layer)
        => (mask.value & (1 << layer)) != 0;
}
