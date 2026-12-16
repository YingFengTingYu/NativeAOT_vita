public static class Rules
{
    public static int Points(int value) => checked(value + Bonus.Points);
}
