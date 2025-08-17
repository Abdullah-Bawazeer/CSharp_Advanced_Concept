namespace ActionDelegate
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Action ParameterLessAction = ParameterLessMethod;

            Action<int> ActionWithIntParameter = ActionWithIntParameterMethod;
            Action<string, int> ActionWithMultipleParameter = ActionWithMultipleParameterMethod;

            ParameterLessAction();
            ActionWithIntParameter(20);
            ActionWithMultipleParameter("Hello " ,88);

            Console.ReadKey();
        }

        private static void ParameterLessMethod()
        {
            Console.WriteLine("\nParameterLessMethod");
        }
        private static void ActionWithIntParameterMethod(int x)
        {
            Console.WriteLine("\n ActionWithIntParameterMethod = " +x);
        } 
        private static void ActionWithMultipleParameterMethod(string Text ,int x)
        {
            Console.WriteLine("\n ActionWithMultipleParameterMethod = " + Text + " and " +x);
        }
    }
}
