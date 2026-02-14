using TerminalGameEngine;
using TerminalGameEngine.Loader;
using TerminalGameEngine.System;

// ==========================================
// Setup do Jogo
// ==========================================

// Carrega configuração
var game = Game.FromConfig("game.yaml");

// Registra namespace do jogo (para resolver tipos nos YAMLs)
TypeRegistry.AddDefaultNamespace("TerminalTetris.Components");

// Registra Systems disponíveis para cenas YAML
SceneLoader.RegisterSystem<EventSystem>("EventSystem");
SceneLoader.RegisterSystem<RenderSystem>("RenderSystem");
SceneLoader.RegisterSystem<CollisionSystem>("CollisionSystem");

// Temporário: usa cena em código para testar
game.SetScene(new TerminalTetris.Scenes.Main());
game.Run();
