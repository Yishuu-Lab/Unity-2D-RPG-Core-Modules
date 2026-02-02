# Player Movement Controller for Top-Down 2D RPG
A lightweight character movement module for Unity Top-Down 2D RPG games. It supports WASD movement and right-click dash, with facing direction logic and animation integration.

## Features
- **WASD Movement**: Smooth character movement using keyboard input
- **Right-Click Dash**: Dash with speed multiplier, cooldown and trail effect
- **Mouse-Driven Facing**: Character flips direction based on mouse position
- **Animation Integration**: Automatically triggers movement animation state
- **Component Validation**: Built-in error checking for required Unity components

## Technical Details
- **Core Component**: `PlayerController.cs` (inherits from `Singleton<PlayerController>`)
- **Input System**: Uses Unity's new Input System (`PlayerControls`)
- **Key Configurable Parameters**
  | Parameter | Description |
  |-----------|-------------|
  | `moveSpeed` | Base movement speed of the character |
  | `dashSpeedMultiplier` | Speed multiplier during dash |
  | `dashDuration` | Duration of the dash effect |
  | `dashCooldown` | Cooldown time between dashes |

## Required Components
Attach these components to the player GameObject in Unity:
- Rigidbody2D
- Animator
- SpriteRenderer
- TrailRenderer (optional, for dash effect)

## How to Use
1. Import the script into your Unity project
2. Attach `PlayerController.cs` to your player character
3. Assign the required components in the Inspector panel
4. Configure movement and dash parameters to fit your game
5. Use **WASD** to move and **Right-Click** to dash

---

# トップダウン2D RPG用プレイヤー移動コントローラー
Unityトップダウン2D RPGゲーム向けの軽量キャラクター移動モジュールです。WASDによる移動と右クリックダッシュに対応し、マウス位置に基づく向き制御とアニメーション連携機能を備えています。

## 機能
- **WASD移動**: キーボード入力によるスムーズなキャラクター移動
- **右クリックダッシュ**: 速度倍率、クールダウン、トレイルエフェクト付きのダッシュ機能
- **マウス追従向き**: マウス位置に基づいたキャラクターの向き反転
- **アニメーション連携**: 移動時のアニメーション状態を自動で切り替え
- **コンポーネント検証**: 必須のUnityコンポーネントのエラーチェック機能付き

## 技術仕様
- **コアコンポーネント**: `PlayerController.cs`（`Singleton<PlayerController>`を継承）
- **入力システム**: Unity新入力システム（`PlayerControls`）を使用
- **主要設定パラメーター**
  | パラメーター | 説明 |
  |-----------|-------------|
  | `moveSpeed` | キャラクターの基礎移動速度 |
  | `dashSpeedMultiplier` | ダッシュ時の速度倍率 |
  | `dashDuration` | ダッシュ効果の持続時間 |
  | `dashCooldown` | ダッシュ間のクールダウン時間 |

## 必要コンポーネント
以下のコンポーネントをUnityのプレイヤーGameObjectにアタッチしてください：
- Rigidbody2D
- Animator
- SpriteRenderer
- TrailRenderer（オプション、ダッシュエフェクト用）

## 使用方法
1. スクリプトをUnityプロジェクトにインポート
2. プレイヤーキャラクターに`PlayerController.cs`をアタッチ
3. Inspectorパネルで必要なコンポーネントを割り当て
4. ゲームに合わせて移動とダッシュのパラメーターを設定
5. **WASDキー**で移動、**右クリック**でダッシュを実行
