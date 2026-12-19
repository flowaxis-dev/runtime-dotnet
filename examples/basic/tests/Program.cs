if (Greeting.For(" Ada ") != "Hello Ada") throw new Exception("greeting");
try
{
    Greeting.For(" ");
    throw new Exception("blank input accepted");
}
catch (ArgumentException)
{
    Console.WriteLine("Both cases passed");
}
