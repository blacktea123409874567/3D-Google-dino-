using Simple3DEngine;

public class DinoGameEngine
{
    private Engine baseEngine;
    private DinoAnimator dinoAnimator;
    private Mesh dinoMesh;
    private List<Mesh> obstacles;
    private Random random;
    private double gameSpeed = 1.0;
    private int score = 0;
    private bool gameOver = false;
    private double obstacleTimer = 0;
    private const double ObstacleInterval = 2.0;
    private const int k = 12;//коэфицент подёма(костыль(надо исправить))
    public DinoGameEngine()
    {
        baseEngine = new Engine();
        dinoAnimator = new DinoAnimator();
        random = new Random();
        obstacles = new List<Mesh>();

        InitializeGame();
    }

    private void InitializeGame()
    {
        baseEngine.Objects.Clear();

        // Создаём динозавра
        dinoMesh = MeshFactory.CreateGoogleDino(DinoPose.Running);
        dinoMesh.Position = new Vector3(-5+k, -2+k, 0+k);
        dinoMesh.Scale = new Vector3(1.5, 1.5, 1);

        // Создаём землю
        var ground = CreateGround();

        baseEngine.Objects.Add(ground);
        baseEngine.Objects.Add(dinoMesh);

        // Настраиваем камеру
        baseEngine.Camera.Position = new Vector3(0, 0, -10);
        baseEngine.Camera.Rotation = new Vector3(0.1, 0, 0);

        score = 0;
        gameOver = false;
        gameSpeed = 1.0;
        obstacleTimer = ObstacleInterval;
    }

    private Mesh CreateGround()
    {
        var ground = new Mesh();
        ground.DisplayChar = '_';

        // Создаём длинную землю
        for (int i = -20; i <= 40; i++)
        {
            ground.Vertices.Add(new Vector3(i, -3 + k, 0 + k));
            if (i % 3 == 0 && i > -15)
            {
                // Добавляем неровности
                ground.Vertices.Add(new Vector3(i + 0.5, -2.8 + k, 0 + k));
            }
        }

        // Соединяем точки
        List<int> groundLine = new List<int>();
        for (int i = 0; i < ground.Vertices.Count; i++)
        {
            groundLine.Add(i);
        }
        ground.Faces.Add(groundLine.ToArray());

        ground.Position = new Vector3(0, 0, 0);

        return ground;
    }

    private void AddObstacle()
    {
        var cactus = MeshFactory.CreateCactus(CactusType.Simple);
        cactus.Scale = new Vector3(0.5, 0.5, 0.5);
        cactus.Position = new Vector3(35, -2.5 + k, 0 + k);
        cactus.DisplayChar = '|';

        obstacles.Add(cactus);
        baseEngine.Objects.Add(cactus);

        // Иногда добавляем двойной кактус
        if (random.NextDouble() > 0.7)
        {
            var cactus2 = MeshFactory.CreateCactus(CactusType.Simple);
            cactus2.Scale = new Vector3(0.5, 0.5, 0.5);
            cactus2.Position = new Vector3(35.5, -2.5 + k, 0 + k);
            cactus2.DisplayChar = '|';

            obstacles.Add(cactus2);
            baseEngine.Objects.Add(cactus2);
        }
    }

    private void UpdateObstacles(double deltaTime)
    {
        // Двигаем препятствия
        for (int i = obstacles.Count - 1; i >= 0; i--)
        {
            obstacles[i].Position = new Vector3(
                obstacles[i].Position.X - gameSpeed * deltaTime * 10,
                obstacles[i].Position.Y,
                obstacles[i].Position.Z
            );

            // Проверка столкновения
            if (CheckCollision(dinoMesh, obstacles[i]))
            {
                gameOver = true;
                dinoAnimator.KillDino();
            }

            // Удаляем вышедшие за экран препятствия
            if (obstacles[i].Position.X < -20)
            {
                baseEngine.Objects.Remove(obstacles[i]);
                obstacles.RemoveAt(i);
                score += 10;
            }
        }

        // Добавляем новые препятствия
        obstacleTimer -= deltaTime;
        if (obstacleTimer <= 0 && !gameOver)
        {
            AddObstacle();
            obstacleTimer = ObstacleInterval / gameSpeed;

            // Постепенно увеличиваем сложность
            if (score > 100) gameSpeed = 1.2;
            if (score > 300) gameSpeed = 1.5;
            if (score > 500) gameSpeed = 1.8;
        }
    }

    private bool CheckCollision(Mesh dino, Mesh obstacle)
    {
        // Простая проверка столкновения по bounding box
        double dinoLeft = dino.Position.X - 1;
        double dinoRight = dino.Position.X + 1;
        double dinoBottom = dino.Position.Y - 1;
        double dinoTop = dino.Position.Y + 2;

        double obstacleLeft = obstacle.Position.X - 0.5;
        double obstacleRight = obstacle.Position.X + 0.5;
        double obstacleBottom = obstacle.Position.Y - 0.5;
        double obstacleTop = obstacle.Position.Y + 1;

        return dinoRight > obstacleLeft &&
               dinoLeft < obstacleRight &&
               dinoTop > obstacleBottom &&
               dinoBottom < obstacleTop;
    }

    public void RunGame()
    {
        Console.CursorVisible = false;
        Console.Title = "Chrome Dino Runner - 3D Version";

        DateTime lastUpdate = DateTime.Now;
        bool jumpCommand = false;
        bool duckCommand = false;

        try
        {
            while (true)
            {
                // Рассчитываем deltaTime
                DateTime now = DateTime.Now;
                double deltaTime = (now - lastUpdate).TotalSeconds;
                lastUpdate = now;

                // Обработка ввода
                if (Console.KeyAvailable)
                {
                    var key = Console.ReadKey(true).Key;

                    switch (key)
                    {
                        case ConsoleKey.Escape:
                            return;
                        case ConsoleKey.Spacebar:
                        case ConsoleKey.UpArrow:
                            jumpCommand = true;
                            break;
                        case ConsoleKey.DownArrow:
                            duckCommand = true;
                            break;
                        case ConsoleKey.R:
                            if (gameOver)
                            {
                                InitializeGame();
                                dinoAnimator.Reset();
                            }
                            break;
                    }
                }

                if (!gameOver)
                {
                    // Обновляем динозавра
                    var newDino = dinoAnimator.UpdateDino(dinoMesh, deltaTime, jumpCommand, duckCommand);
                    newDino.Position = dinoMesh.Position;
                    newDino.Scale = dinoMesh.Scale;

                    // Заменяем динозавра в сцене
                    int dinoIndex = baseEngine.Objects.IndexOf(dinoMesh);
                    if (dinoIndex >= 0)
                    {
                        baseEngine.Objects[dinoIndex] = newDino;
                        dinoMesh = newDino;
                    }

                    // Обновляем препятствия
                    UpdateObstacles(deltaTime);

                    // Увеличиваем счёт
                    score += (int)(deltaTime * 10);
                }

                // Сбрасываем команды
                jumpCommand = false;
                duckCommand = false;

                // Рендерим сцену
                baseEngine.renderer.RenderScene(baseEngine.Objects, baseEngine.Camera);
                baseEngine.renderer.Display();

                // Отображаем UI
                Console.SetCursorPosition(0, 45);
                Console.WriteLine("=== CHROME DINO RUNNER ===");
                Console.WriteLine($"Score: {score}");
                Console.WriteLine($"Speed: {gameSpeed:F1}x");
                Console.WriteLine(gameOver ? "GAME OVER! Press R to restart" : "RUNNING!");
                Console.WriteLine("\nControls:");
                Console.WriteLine("SPACE/UP - Jump");
                Console.WriteLine("DOWN - Duck");
                Console.WriteLine("R - Restart (after game over)");
                Console.WriteLine("ESC - Exit");

                // Задержка для стабильного FPS
                Thread.Sleep(16); // ~60 FPS
            }
        }
        finally
        {
            Console.CursorVisible = true;
        }
    }
}