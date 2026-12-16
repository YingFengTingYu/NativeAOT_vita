public static class Game
{
    public static int Calculate(int value) => Rules.Points(Level.Load($"<stage name='stage-{value}' />"));
}
