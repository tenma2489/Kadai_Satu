using UnityEngine;

public class Enemies : MonoBehaviour
{

    /// <summary>
    /// 敵の数
    /// </summary>
    private const int EnemyNum = 8;

    /// <summary>
    /// 敵リスト
    /// </summary>
    [SerializeField]
    private Enemy[] enemies_ = new Enemy[EnemyNum];

    /// <summary>
    /// プレイヤー
    /// </summary>
    [SerializeField]
    private PlayerMove player_ = null;

    /// <summary>
    /// 更新
    /// </summary>
    void Update()
    {
        // プレイヤーを原点とした空間に全ての敵を移す為のプレイヤーのワールド行列の逆行列を取得する
        var invMatrix = player_.worldMatrix.inverse;

        // ターゲット可能な敵の一覧を更新する
        for (int i = 0; i < enemies_.Length; ++i)
        {

            // 敵の座標をプレイヤーを原点とした空間に持ってくる
            Vector4 pos = enemies_[i].transform.position;
            // 位置関係も考慮する為、同次座標系にする
            pos.w = 1;

            // プレイヤーから見た敵までのベクトル
            var playerToEnemy = invMatrix * pos;

            // Z＋方向ならプレイヤーの前方にいると判断出来る
            if (0 < playerToEnemy.z)
            {
                enemies_[i].SetTarget(true);
            }
            else
            {
                enemies_[i].SetTarget(false);
            }
        }

    }

}
