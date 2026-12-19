using UnityEngine;

public class Enemy : MonoBehaviour
{
    /// <summary>
    /// ターゲットとして設定する
    /// </summary>
    /// <param name="enable">true:設定する / false:解除する</param>
    public void SetTarget(bool enable)
    {
        // マテリアルの色を変更する
        MeshRenderer meshRenderer = GetComponent<MeshRenderer>();
        meshRenderer.materials[0].color = enable ? Color.red : Color.white;
    }
}
