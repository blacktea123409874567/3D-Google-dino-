using Simple3DEngine;

public class Animator
{
    private double time = 0;

    public void Update(Mesh mesh, double deltaTime)
    {
        time += deltaTime;

        // Простая анимация динозавра (ходьба)
        if (mesh.Vertices.Count > 20) // предположим, что это динозавр
        {
            // Анимируем ноги
            double legSwing = Math.Sin(time * 3) * 0.2;

            // Пример: перемещаем вершины ног
            // (нужно знать индексы вершин ног в конкретной модели)
        }

        // Анимация кактуса (лёгкое покачивание)
        if (mesh.DisplayChar == '♣' || mesh.DisplayChar == '●' || mesh.DisplayChar == '◎')
        {
            mesh.Rotation = new Vector3(
                Math.Sin(time * 0.5) * 0.05,
                mesh.Rotation.Y,
                mesh.Rotation.Z
            );
        }
    }

    public void UpdateAll(List<Mesh> objects, double deltaTime)
    {
        foreach (var obj in objects)
        {
            Update(obj, deltaTime);
        }
    }
}