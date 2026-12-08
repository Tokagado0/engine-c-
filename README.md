# Android Engine (C# / .NET for Android) — 2D + 3D

Engine nativa com editor na própria tela. Tudo em C#, UI montada em código.
Modo 2D (Canvas) e modo 3D (OpenGL ES 2.0: cubo, esfera, plano, luz, câmera orbital).

## Gerar o APK só com o celular (GitHub Actions)
1. Crie conta grátis em github.com e um repositório novo (use o navegador em "Site para computador").
2. Extraia o zip e envie TODOS os arquivos .cs, o .csproj, .gitignore e README/HANDOFF (Add file > Upload files).
3. Add file > Create new file. No nome digite: `.github/workflows/build.yml` e cole o conteúdo do arquivo build.yml. Commit.
4. Aba Actions: aguarde o build (~5-10 min). O APK aparece em Releases (lado direito do repo) para baixar e instalar.
   (Se der erro, abra o log, copie a mensagem e mande para o Claude corrigir.)

## Como estender
- Novo comportamento: classe que herda `Component` (veja Rotator.cs) + `go.AddComponent<MeuComp>()`.
- Nova forma 3D: `Mesh.cs` (enum MeshType + Mesh.Create).
- UI: `EditorUi.cs`. Lógica global: `GameEngine.cs`.
