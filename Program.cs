using TerminalGameEngine;
using TerminalGameEngine.Loader;
using TerminalGameEngine.System;
using TerminalTetris.Schemas;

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

// Registra schemas customizados
SchemaRegistry.Register(new TetrominoSchema());

// Roda usando a cena definida no game.yaml (initialScene)
game.Run();
