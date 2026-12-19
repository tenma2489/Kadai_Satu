using UnityEngine;


public class PlayerMove : MonoBehaviour
{
    //移動ベクトル
   private Vector3 vector_ = new Vector3(0.0f, 0.0f, 0.0f);

    //移動量
    private const float scalar_ = 0.1f;

    void Update()
    {
       
        vector_.z = 0;

        if (Input.GetKey(KeyCode.W))
        {
            // 移動ベクトルの z 要素に移動量を設定する
            vector_.z = -scalar_;
        }
        if (Input.GetKey(KeyCode.S))
        {
            // 移動ベクトルの z 要素に移動量を設定する
            vector_.z = scalar_;
        }

        // 現在の座標を取得する
        var pos = transform.position;

        // 現在の座標に移動ベクトルを加える
        pos.x += vector_.x;
        pos.y += vector_.y;
        pos.z += vector_.z;

        // 計算した座標を更新する
        transform.position = pos;
    }
}
