using System;
using System.Threading;

namespace Simple3DEngine
{
    public class InputManager
    {
        public void PrintControls()
        {
            Console.WriteLine("=== CONTROLS ===");
            Console.WriteLine("Camera Movement:");
            Console.WriteLine("  W/S - Rotate Camera X");
            Console.WriteLine("  A/D - Rotate Camera Y");
            Console.WriteLine("  Q/E - Rotate Camera Z");
            Console.WriteLine("  I/K - Move Forward/Backward");
            Console.WriteLine("  J/L - Move Left/Right");
            Console.WriteLine("  U/O - Move Up/Down");
            Console.WriteLine("\nObject Management:");
            Console.WriteLine("  1 - Add Cube");
            Console.WriteLine("  2 - Add Pyramid");
            Console.WriteLine("  3 - Add Plane");
            Console.WriteLine("  4 - Remove Last Object");
            Console.WriteLine("  5 - Rotate All Objects");
            Console.WriteLine("  R - Reset Scene");
            Console.WriteLine("  ESC - Exit");
            Console.WriteLine("================\n");
        }

        public bool ProcessInput(Engine engine)
        {
            if (!Console.KeyAvailable)
                return true;

            var key = Console.ReadKey(true).Key;

            if (key == ConsoleKey.Escape)
                return false;

            double rotationStep = 0.1;
            double moveStep = 0.5;

            switch (key)
            {
                // Вращение камеры
                case ConsoleKey.W:
                    engine.Camera.Rotate(new Vector3(rotationStep, 0, 0));
                    break;
                case ConsoleKey.S:
                    engine.Camera.Rotate(new Vector3(-rotationStep, 0, 0));
                    break;
                case ConsoleKey.A:
                    engine.Camera.Rotate(new Vector3(0, rotationStep, 0));
                    break;
                case ConsoleKey.D:
                    engine.Camera.Rotate(new Vector3(0, -rotationStep, 0));
                    break;
                case ConsoleKey.Q:
                    engine.Camera.Rotate(new Vector3(0, 0, rotationStep));
                    break;
                case ConsoleKey.E:
                    engine.Camera.Rotate(new Vector3(0, 0, -rotationStep));
                    break;

                // Движение камеры
                case ConsoleKey.I:
                    engine.Camera.Move(new Vector3(0, 0, moveStep));
                    break;
                case ConsoleKey.K:
                    engine.Camera.Move(new Vector3(0, 0, -moveStep));
                    break;
                case ConsoleKey.J:
                    engine.Camera.Move(new Vector3(-moveStep, 0, 0));
                    break;
                case ConsoleKey.L:
                    engine.Camera.Move(new Vector3(moveStep, 0, 0));
                    break;
                case ConsoleKey.U:
                    engine.Camera.Move(new Vector3(0, moveStep, 0));
                    break;
                case ConsoleKey.O:
                    engine.Camera.Move(new Vector3(0, -moveStep, 0));
                    break;

                // Управление объектами
                case ConsoleKey.D1:
                    engine.AddCube();
                    break;
                case ConsoleKey.D2:
                    engine.AddPyramid();
                    break;
                case ConsoleKey.D3:
                    engine.AddPlane();
                    break;
                case ConsoleKey.D4:
                    engine.RemoveLastObject();
                    break;
                case ConsoleKey.D5:
                    engine.RotateAllObjects();
                    break;
                case ConsoleKey.R:
                    engine.ResetScene();
                    break;
            }

            Thread.Sleep(16); // ~60 FPS
            return true;
        }
    }
}