using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using static AutoSimExample.MouseOperations;
using System.Windows.Forms;

namespace AutoSimExample
{
    internal class Program
    {
        private static PatientInfo _patientInfo;
        static void Main(string[] args)
        {
            Console.WriteLine("Press any key to start...");

            Console.ReadKey();

            while (!Console.KeyAvailable)
            {
                MousePoint position = GetCursorPosition();

                Console.SetCursorPosition(0, 1); // Write on line 1
                Console.Write($"X: {position.X}, Y: {position.Y}     ");

                Thread.Sleep(50); // Update 20 times/sec
            }

            _patientInfo = new PatientInfo()
            {
                PatID = "202612051234",
                FirstName = "Peter",
                LastName = "Parker",
                Sex = "Male",
                BirthDate = "20261205"
            };
            SchedulePatient();
        }
        private static void SchedulePatient()
        {
            //Add patient and write first name
            MousePoint position = new MousePoint(50, 380);
            DoubleClickAndWrite(position, _patientInfo.FirstName);

            //Last name
            CheckIfMoved(position);
            position = new MousePoint(50, 450);
            DoubleClickAndWrite(position, _patientInfo.LastName);

            //patient ID
            CheckIfMoved(position);
            position = new MousePoint(50, 520);
            DoubleClickAndWrite(position, _patientInfo.PatID);

            //BirthDate
            CheckIfMoved(position);
            position = new MousePoint(50, 650);
            DoubleClickAndWrite(position, _patientInfo.BirthDate);
        }
        private static void DoubleClickAndWrite(MousePoint position, string msg)
        {
            SetCursorPosition(position);
            Thread.Sleep(100);

            CheckIfMoved(position);
            DoubleMouseClick();

            Thread.Sleep(100);
            SendKeys.SendWait(msg);

            Thread.Sleep(1000);
        }
        private static void CheckIfMoved(MousePoint position)
        {
            MousePoint currentMp = GetCursorPosition();
            if (currentMp.X != position.X || currentMp.Y != position.Y)
            {
                Environment.Exit(0);
            }
        }
    }
}
