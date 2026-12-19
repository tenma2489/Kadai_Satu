using UnityEngine;
using UnityEngine.InputSystem;


public class PlayerMove : MonoBehaviour
{
    /// <summary>
	/// 弾のPrefab
	/// </summary>
	[SerializeField] private GameObject bulletPrefab_;




    /// <summary>
    /// カタパルトオブジェクト
    /// </summary>
    private GameObject catapult_;

    /// <summary>
    /// 弾オブジェクト
    /// </summary>
    private Bullet bullet_;


    // ゲーム空間上での位置と向きを表す行列
    public Matrix4x4 worldMatrix { get; set; } = new Matrix4x4();

    /// <summary>
    /// 開始処理
    /// </summary>
    private void Start()
    {
        FindCatapult();
        InstantiateBullet();
       // 単位行列に初期化する
       worldMatrix = Matrix4x4.identity;
    }





    void Update()
    {
        Vector3 vec = new Vector3();

        if (Input.GetKey(KeyCode.W))
        {
            // 移動ベクトルの z 要素に移動量を設定する
            vec.z = 0.5f;
        }
        if (Input.GetKey(KeyCode.S))
        {
            vec.z = -0.5f;
        }

        // 平行移動行列
        Matrix4x4 transMatrix = Matrix4x4.Translate(vec);

        float rad_y = 0.0f;
        // 角度を更新する
        if (Input.GetKey(KeyCode.LeftArrow))
        {
            rad_y = -2.0f;
        }
        if (Input.GetKey(KeyCode.RightArrow))
        {
            rad_y = 2.0f;
        }
        // 回転行列
        Matrix4x4 rotMatrix_y = Matrix4x4.Rotate(Quaternion.Euler(0, rad_y, 0));

        float rad_z = 0.0f;
        if (Input.GetKey(KeyCode.UpArrow))
        {
            rad_z = 2.0f;
        }
        if (Input.GetKey(KeyCode.DownArrow))
        {
            rad_z = -2.0f;
        }
        // 回転行列
        Matrix4x4 rotMatrix_z = Matrix4x4.Rotate(Quaternion.Euler(0, 0, rad_z));

        // ゲーム空間上の行列に、現在のフレームの変化を表す行列を掛け合わせて更新する
        worldMatrix = worldMatrix * (transMatrix * rotMatrix_y);
        worldMatrix = worldMatrix * (transMatrix * rotMatrix_z);


        // ゲーム空間上の行列から座標、回転、拡大縮小を取得して設定する
        transform.position = worldMatrix.GetColumn(3);
        transform.rotation = worldMatrix.rotation;
        transform.localScale = worldMatrix.lossyScale;


      if(Input.GetKey(KeyCode.Z))
        {
            OnFirePerformed();
        }
    }


        /// <summary>
        /// 発射ボタンが押されたときの処理
        /// </summary>
        /// <param name="ctx"></param>
    private void OnFirePerformed()
    {
      
        if (!bullet_)
        {
            return;
        }

        bullet_.transform.SetParent(null);
        bullet_.Fire(catapult_.transform.forward);

        bullet_ = null;

        // 次弾を装填する
        LoadBullet();
    }

    /// <summary>
    /// 次弾を装填する
    /// </summary>
    private async void LoadBullet()
    {
        // 1秒待つ
        await Awaitable.WaitForSecondsAsync(1f);

        // 弾を生成する
        InstantiateBullet();
    }

    /// <summary>
    /// Catapult を探す
    /// </summary>
    private void FindCatapult()
    {
        // Player の子供から Catapult を探す
        catapult_ = transform.Find("Catapult")?.gameObject;
    }

    /// <summary>
    /// Bullet をインスタンス化する
    /// </summary>
    private void InstantiateBullet()
    {
        // Prefab の Bullet を生成してアタッチする
        if (bulletPrefab_ != null)
        {
            bullet_ = Instantiate(bulletPrefab_, catapult_.transform)?.GetComponent<Bullet>();
        }
    }
}


      


