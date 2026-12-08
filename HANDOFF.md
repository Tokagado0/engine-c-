# HANDOFF — Android Engine (C# / .NET for Android)

> Cole este documento no início de uma nova conversa com o Claude.
> Contexto: engine 100% feita no celular + IA. Sem PC e sem SDK local. O APK é gerado na nuvem (GitHub Actions).
> **Status honesto: o código NUNCA foi compilado.** Foi escrito e revisado só por leitura.

---

## 1) Arquitetura atual

**Plataforma:** .NET 8 for Android (`net8.0-android`), minSdk 24, saída APK.
Manifest gerado automaticamente pelo atributo `[Activity]` em `MainActivity.cs`. UI 100% em código (sem XML).
ApplicationId: `com.exemplo.androidengine`.

**Padrão:** GameObject + Components (estilo Unity simplificado).

- `Component` (abstract): `Owner`, `Start()`, `Update(dt)`, `Draw(Canvas)`.
- `GameObject`: lista de componentes, `Name`, `Scene`, sempre tem um `Transform` (2D). `AddComponent<T>()`, `GetComponent<T>()`.
- `Scene`: lista de objetos, `Bounds` (RectF, usado pela física 2D), `Selected`, `HitTest` (2D), `SaveState()/RestoreState()` (Play → Parar restaura posição/velocidade/rotação).
- `GameEngine`: núcleo. Tem duas cenas (`Scene` = 2D, `Scene3D` = 3D), `Camera3D`, `IsPlaying`, `SyncRoot` (lock entre thread de UI e threads de render). Cria o "Chão" 3D no construtor. Métodos: `Update`, `Draw`, `Play`, `Stop`, `CreateObject(ShapeType)`, `CreateObject3D(MeshType)`.

**Pipeline 2D:** `GameView` (SurfaceView) com thread própria ~60 FPS → `Engine.Update` + `Engine.Draw(Canvas)`. Toque: seleciona/arrasta objetos.
Componentes: `Transform` (Vec2 + rotação), `ShapeRenderer` (círculo/quadrado, contorno quando selecionado), `RigidBody2D` (gravidade 900, quique nas bordas de `Scene.Bounds`).

**Pipeline 3D:** `GameView3D` (GLSurfaceView, ES 2.0, render contínuo) + `Renderer3D` (shader próprio: MVP + luz direcional + realce de seleção; chama `Engine.Update` a cada frame). Toque: 1 dedo = órbita, pinça = zoom (`Camera3D`: Yaw/Pitch/Distance/Target).
Componentes: `Transform3D` (Position, Rotation em graus, Scale), `MeshRenderer` (MeshType + Color), `RigidBody3D` (gravidade 9.8, quique no chão y=0), `Rotator` (gira o objeto; modelo para scripts).
Malhas procedurais em `Mesh.cs`: Cube, Sphere, Plane (vértices intercalados pos+normal, stride 24 bytes).

**Editor (`EditorUi`):** barra rolável (Play/Parar, alternar Modo 2D/3D, +Círculo, +Quadrado, +Cubo, +Esfera, Próximo, Excluir), viewport (2D ou 3D, só um visível), inspetor (tamanho/escala, gravidade, 6 cores). Seleção 3D por botão "Próximo".

**Build:** GitHub Actions (`.github/workflows/build.yml`) → `dotnet build -t:SignAndroidPackage` → APK em Releases + artifact.

**Namespaces:** `AndroidEngine` (MainActivity), `.Core` (GameEngine, GameView, GameView3D, Camera3D, Vec2, Vec3), `.Scenes` (Scene, GameObject, Component), `.Components` (Transform, Transform3D, ShapeRenderer, MeshRenderer, RigidBody2D/3D, Rotator), `.Graphics3D` (Mesh, Renderer3D), `.UI` (EditorUi).

---

## 2) Estrutura de pastas e arquivos

Pasta única (sem subpastas de código), porque o upload é feito pelo celular.

```
AndroidEngine.csproj      MainActivity.cs
Vec2.cs  Vec3.cs  Camera3D.cs  GameEngine.cs
GameView.cs  GameView3D.cs  Renderer3D.cs  Mesh.cs
Component.cs  GameObject.cs  Scene.cs
Transform.cs  Transform3D.cs  ShapeRenderer.cs  MeshRenderer.cs
RigidBody2D.cs  RigidBody3D.cs  Rotator.cs
EditorUi.cs
README.md  HANDOFF.md  .gitignore
build.yml                         (cópia na raiz, para facilitar)
.github/workflows/build.yml       (local correto, o GitHub só lê daqui)
```

---

## 3) O que já foi implementado

- Game loop 2D (thread própria) e 3D (GLSurfaceView), com lock compartilhado.
- Cenas 2D e 3D independentes; Play/Parar com restauração de estado.
- Sistema de componentes; física simples 2D e 3D (sem colisão entre objetos).
- Renderização 2D (Canvas) e 3D (OpenGL ES 2.0 com luz).
- Editor: criar, excluir, selecionar, editar tamanho/gravidade/cor; arrastar objetos 2D; câmera orbital 3D.
- Alterações desta sessão: `Spinner` renomeado para `Rotator` (evita conflito de nome com `Android.Widget.Spinner`, que é importado implicitamente); log de erro de compilação de shader (`adb logcat`, tag `AndroidEngine`); workflow agora instala o Android SDK explicitamente antes de compilar.

---

## 4) Próximo passo exato

1. **Rodar o primeiro build no GitHub Actions** (aba Actions → Build APK → Run workflow) e instalar o APK.
   - Se falhar: copiar a **primeira linha `error CS....` ou `error XA....`** do log e enviar ao Claude.
   - Riscos conhecidos: (a) nunca compilado; (b) .NET 8 saiu de suporte em nov/2026, então o workload `android` do .NET 8 pode ter mudado ou ser removido; se o passo "Instalar workload" falhar, migrar para `net10.0-android` e `dotnet-version: '10.0.x'` (csproj + workflow).
2. Só depois que o app abrir e funcionar: **salvar/carregar cenas em JSON** (`SceneSerializer.cs` + botões Salvar/Carregar na barra).

## Roadmap
Seleção 3D por toque (ray picking), colisão entre objetos, sprites/texturas, importar .obj, áudio, sistema de scripts, painel de hierarquia, exportar jogo.
