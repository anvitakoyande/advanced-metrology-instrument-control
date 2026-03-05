<<<<<<< HEAD
### **README — Keithley 2635 Project**



This project implements automated I–V characterization workflows for the Keithley 2635 SourceMeter Unit (SMU) using C#.

A graphical user interface (Windows Forms) and a console interface are provided.



The system communicates with the SMU through TCP/IP, sends configuration \& sweep commands, gathers measurements, and automatically saves CSV files and plots.



FinalCode/               → Backend measurement routines (ProgramAuto.cs + Program.cs)

UserInterface1/          → Final working Windows Forms UI

README.md                → Documentation file

Keithley\_2635\_Report.pdf → Lab report





**--Requirements--**



* Visual Studio 2022
* .NET Framework 4.8 (UI project)
* Keithley 2635 connected via Ethernet
* PC on same subnet
* IP: 192.168.1.237
* Port: 5025
* ScottPlot v4 NuGet package





**--How to Run--**

* **Option A — GUI**



Open UserInterface1 project



Press Start



Click any routine button



* **Option B — Console**



Open FinalCode project



Start program



Select routine from menu





**--Author--**



Anvita Koyande

Student (M.Sc. Automation \& Robotics)

TU Dortmund Universität




=======
# advanced-metrology-instrument-control
Software interface for automating precision measurements using a Keithley 2635 instrument.
>>>>>>> 5a3c553940f914e8e6cad1add32d9e0532a1d7ac
