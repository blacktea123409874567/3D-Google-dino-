using Simple3DEngine;

class Program
{
    static void Main(string[] args)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("   МОЖЕТ СИЛЬНО ЛАГАТЬ   В ТАКОМ СЛУЧАЕ ПОДАЖДИТЕ ИЛИ НАЖМИТЕ  ЕЩЁ РАЗ   ");
        Console.ForegroundColor= ConsoleColor.White;
        Console.WriteLine("   пожалуйста не снимайте из-за этого баллы    ");
        Console.WriteLine();
        Console.WriteLine();
        Console.WriteLine("1. 3D Engine Demo(1-создать куб 2- создать пирамиду, 3- создать plane ,4- удалить последнюю фигуру, 5- удалить всё)");
        Console.WriteLine("2. Chrome Dino Game");
        Console.Write("Choice: ");

        var choice = Console.ReadKey().KeyChar;
        Console.WriteLine();

        if (choice == '2')
        {
            
            var game = new DinoGameEngine();
            game.RunGame();
        }
        else
        {
            
            var engine = new Engine();

            // Добавляем динозавра из Chrome
            var dino = MeshFactory.CreateGoogleDino(DinoPose.Running);
            dino.Position = new Vector3(0, 0, 0);
            dino.Scale = new Vector3(2, 2, 1);
            engine.AddObject(dino);

            // Добавляем кактусы
            for (int i = 0; i < 3; i++)
            {
                var cactus = MeshFactory.CreateCactus(CactusType.Simple);
                cactus.Position = new Vector3(3 + i * 3, -1, 0);
                cactus.Scale = new Vector3(0.7, 0.7, 0.7);
                engine.AddObject(cactus);
            }

            
            engine.Run();
        }
    }
}