# AutoSimExample
A simplified version of the AutoSimRT script. This script contains a few point and click events which can be customized to create new automations.

The script consists of three classes, PatientInfo, MouseOperations, and Program. The PatientInfo is just a standard class with a collection of patient related information gathered in one place. 

MouseOperations consists of methods which can perform actions of a cursor, such as clicking and moving.

Lastly, the Program class is where everything happens.

Instructions of use
-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

Start by downloading the script either through "download zip" or "open with visual studio" up in the right corner.
Once you have it downloaded and placed somewhere on your computer, open the solution (file ending with .sln)
You should now be able to run the script.

The script opens a terminal, which gives you the current position of your cursor. It can be used to map out positions where you want the script to perform clicks. 

It also states "Press any key to start". When a key is pressed it will run all actions in the method "SchedulePatient".

Before running the script, open an empty document. The script will try and write the patient info on your screen. Run the script, open your document, then bring back your terminal in focus and press any key. Watch it write the information in the document.

Here are some exercises you can try 
1. Change the information of the example patient
2. Add another one patient and run it after the first one.
3. Change the position of the cursor for each event.
4. Create a sequence of events that changes the font in Word before writting the patient info.
