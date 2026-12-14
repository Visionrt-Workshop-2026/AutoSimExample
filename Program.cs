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

            Console.WriteLine("Press any key to start...\n");

            Console.WriteLine("Current cursor position:");

            while (!Console.KeyAvailable)
            {
                MousePoint position = GetCursorPosition();

                Console.SetCursorPosition(0, 3); // Write on line 3
                Console.Write($"X: {position.X}, Y: {position.Y}     ");

                Thread.Sleep(50); // Update 20 times/sec
            }

            _patientInfo = new PatientInfo() //Example patient with fake ID
            {
                PatID = "202612051234",
                FirstName = "Peter",
                LastName = "Parker",
                Sex = "Male",
                BirthDate = "20261205"
            };
            SchedulePatient(); //Runs all the mouse movements and writes the patient info
        }
        private static void SchedulePatient()
        {
            //Add patient and write first name
            MousePoint position = new MousePoint(50, 380);
            DoubleClickAndWrite(position, _patientInfo.FirstName);

            //Last name
            CheckIfMoved(position); //fail safe check to see if the mouse has moved from the last position, if so exit the program
            position = new MousePoint(50, 450); //Change to a position that fits your screen for last name
            DoubleClickAndWrite(position, _patientInfo.LastName);

            //patient ID
            CheckIfMoved(position); //fail safe check to see if the mouse has moved from the last position, if so exit the program
            position = new MousePoint(50, 520); //Change to a position that fits your screen
            DoubleClickAndWrite(position, _patientInfo.PatID);

            //BirthDate
            CheckIfMoved(position); //fail safe check to see if the mouse has moved from the last position, if so exit the program
            position = new MousePoint(50, 650); //Change to a position that fits your screen
            DoubleClickAndWrite(position, _patientInfo.BirthDate);
        }
        private static void DoubleClickAndWrite(MousePoint position, string msg) //Example method to move the mouse to a position, double click, and write the message
        {
            SetCursorPosition(position);
            Thread.Sleep(100); //Wait for the mouse to move to the position

            CheckIfMoved(position);
            DoubleMouseClick();

            Thread.Sleep(100);
            SendKeys.SendWait(msg); //Write the message

            Thread.Sleep(1000);
        }
        private static void CheckIfMoved(MousePoint position) //Check if the mouse has moved from the last position, if so exit the program
        {
            MousePoint currentMp = GetCursorPosition();
            if (currentMp.X != position.X || currentMp.Y != position.Y)
            {
                Environment.Exit(0);
            }
        }
    }
}
