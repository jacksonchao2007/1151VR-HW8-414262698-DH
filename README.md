Github連結: https://github.com/jacksonchao2007/1151VR-HW8-414262698-DH
Youtube連結: https://youtu.be/6aD0mhF0JH4
說明製作流程和相關操作: 本專案以 Unity 6 製作 2D 物理跳躍遊戲，首先在 GameScene 配置背景、雲朵平台與終點旗，為雲朵加入 Box Collider 2D，並將終點旗勾選 Is Trigger。接著為角色 cat 掛載 Rigidbody2D（Gravity Scale 設為 3 並鎖定 Z 軸旋轉）、Circle Collider 2D 與 Animator，利用 cat_walk1 至 cat_walk3 建立 Walk 動畫並設定 Speed 參數切換待機與移動狀態。程式方面，撰寫 PlayerController.cs 以 AddForce 實現移動與跳躍、依方向翻轉角色並偵測終點旗觸發場景切換；同時撰寫 CameraController.cs 同步相機 Y 軸高度，並建立 ClearScene 與 ClearDirector.cs 完成過關後重玩流程。操作方式為左右方向鍵移動、Space 鍵跳躍，碰觸終點旗後自動切換至過關畫面，點擊滑鼠左鍵即可重新開始。
