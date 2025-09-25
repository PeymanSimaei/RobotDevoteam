using RobotDevoteam.Enums;
using RobotDevoteam.Models;
using System;

namespace RobotDevoteam
{
    internal class Program // veta skillnaden mellan internal, privat och sync, kunna acses modifyes
    {
        static void Main(string[] args)
        {
            Room room = CreateRoom();
            Robot robot = CreateRobot(room);

            Console.WriteLine("Robot ready! Enter commands (L,R,F). Type EXIT to quit.");

            StartMoving(robot);// start moving

            Console.WriteLine("Program ended.");
        }

        private static Room CreateRoom()
        {
            Console.WriteLine("Enter room size (width height):");
            string[]? roomInput = Console.ReadLine()?.Split();

            int width = int.Parse(roomInput[0]);
            int height = int.Parse(roomInput[1]);

            return new Room(width, height);
        }

        private static Robot CreateRobot(Room room)
        {
            Console.WriteLine("Enter robot start position (x y Direction):");
            string[]? robotInput = Console.ReadLine()?.Split();

            int startX = int.Parse(robotInput[0]);
            int startY = int.Parse(robotInput[1]);
            Direction dir = Enum.Parse<Direction>(robotInput[2]);

            return new Robot(room, startX, startY, dir);
        }

        private static void StartMoving(Robot robot)
        {
            Console.Write("\nCommands: ");
            string? command = Console.ReadLine()?.Trim().ToUpper();

            if (!string.IsNullOrEmpty(command))
            {
                robot.ExecuteCommands(command);
                Console.WriteLine("Report: " + robot.Report());
            }
        }
    }
}
