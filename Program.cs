using System;
using System.Threading;

namespace ModularPlumbingSystem
{
    class Program
    {
        static void Main()
        {
            // 0. Display Academic Identity
            DisplayAcademicHeader();

            // 1. Build the Engine
            PlumbingEngine myPlumbingEngine = new PlumbingEngine();

            // 2. Build Diverse Compartments (Locations)
            PlumbingZone hostelA = new PlumbingZone("Hostel Wing A", new WaterValve("Wing A Valve"));
            hostelA.AddSensor(new TankLevelSensor("Overhead Tank"));
            hostelA.AddSensor(new FlowSensor("Main Pipe"));
            hostelA.AddSensor(new MoistureSensor("Basement Floor"));

            PlumbingZone hostelB = new PlumbingZone("Hostel Wing B", new WaterValve("Wing B Valve"));
            hostelB.AddSensor(new FlowSensor("Shower Line"));

            PlumbingZone cafeteria = new PlumbingZone("Cafeteria Kitchen", new WaterValve("Kitchen Valve"));
            cafeteria.AddSensor(new FlowSensor("Sink Pipe"));

            PlumbingZone scienceLab = new PlumbingZone("Science Block", new WaterValve("Lab Main Valve"));
            scienceLab.AddSensor(new FlowSensor("Chemical Sink"));
            scienceLab.AddSensor(new MoistureSensor("Lab Floor"));

            // 3. Install Compartments into the Engine
            myPlumbingEngine.InstallCompartment(hostelA);
            myPlumbingEngine.InstallCompartment(hostelB);
            myPlumbingEngine.InstallCompartment(cafeteria);
            myPlumbingEngine.InstallCompartment(scienceLab);

            // 4. System Boot Sequence
            SimulateProcessing("MOUNTING COMPARTMENTS AND SENSORS", 15);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n[ SYSTEM ONLINE - ENGINES RUNNING ]\n");
            Console.ResetColor();

            // Give base safe values so the dashboard looks alive immediately
            myPlumbingEngine.TriggerSimulatedEvent("Cafeteria Kitchen", "Sink Pipe", 10.5);
            myPlumbingEngine.TriggerSimulatedEvent("Hostel Wing A", "Main Pipe", 15.2);
            myPlumbingEngine.TriggerSimulatedEvent("Hostel Wing B", "Shower Line", 18.0);

            // 5. THE INTERACTIVE CONTROL PANEL
            bool isEngineRunning = true;

            while (isEngineRunning)
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("\n==================================================");
                Console.WriteLine("   SMART PLUMBING COMMAND CENTER");
                Console.WriteLine("==================================================");
                Console.ResetColor();
                Console.WriteLine("1. Simulate Normal Usage (Cafeteria & Hostels)");
                Console.WriteLine("2. Simulate Burst Pipe (Science Block)");
                Console.WriteLine("3. Simulate Tank Emptying (Triggers Auto-Pump)");
                Console.WriteLine("4. Simulate Dry Borehole (Pump Protection Trigger)");
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("5. ENTER LIVE TELEMETRY DASHBOARD (Real-Time)");
                Console.ResetColor();
                Console.WriteLine("6. Turn Off Engine (Exit)");
                Console.Write("\nSelect a command (1-6): ");

                string choice = Console.ReadLine() ??"";

                switch (choice)
                {
                    case "1":
                        SimulateProcessing("TRANSMITTING NORMAL FLOW PARAMETERS", 10);
                        myPlumbingEngine.TriggerSimulatedEvent("Cafeteria Kitchen", "Sink Pipe", 14.0);
                        break;
                    case "2":
                        SimulateProcessing("INJECTING CRITICAL PRESSURE ANOMALY", 15);
                        myPlumbingEngine.TriggerSimulatedEvent("Science Block", "Chemical Sink", 85.0);
                        myPlumbingEngine.TriggerSimulatedEvent("Science Block", "Lab Floor", 1.0);
                        break;
                    case "3":
                        SimulateProcessing("DRAINING OVERHEAD TANK TO 15%", 20);
                        myPlumbingEngine.TriggerSimulatedEvent("Hostel Wing A", "Overhead Tank", 15.0);
                        break;
                    case "4":
                        SimulateProcessing("SIMULATING GROUNDWATER DEPLETION", 15);
                        myPlumbingEngine.TriggerSimulatedEvent("Hostel Wing A", "Main Pipe", 0.0);
                        break;
                    case "5":
                        RunFuturisticDashboard(myPlumbingEngine);
                        break;
                    case "6":
                        SimulateProcessing("SAFELY CLOSING ALL VALVES AND SHUTTING DOWN", 20);
                        isEngineRunning = false;
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("\n[ERROR] Invalid command. Try again.");
                        Console.ResetColor();
                        break;
                }
            }
        }

        // ==========================================
// ==========================================
        // UI HELPER: THE FUTURISTIC LIVE DASHBOARD
        // ==========================================
        static void RunFuturisticDashboard(PlumbingEngine engine)
        {
            Console.Clear();
            Random rand = new Random();
            SimulateProcessing("ESTABLISHING SECURE CONNECTION TO SENSOR GRID", 10);
            Console.Clear(); // Give it a perfectly clean slate before starting
            
            // The characters that make up the spinning animation
            char[] spinner = { '|', '/', '-', '\\' };

            for (int i = 0; i < 60; i++)
            {
                Console.SetCursorPosition(0, 0); 
                Console.ForegroundColor = ConsoleColor.DarkCyan;
                Console.WriteLine("================================================================================");
                
                // Animated Blinking "LIVE" Dot
                Console.ForegroundColor = ConsoleColor.Cyan;
                string liveIndicator = (i % 2 == 0) ? "● LIVE" : "○ LIVE";
                Console.WriteLine($"  GLOBAL PLUMBING TELEMETRY FEED | {liveIndicator,-6} | TIMESTAMP: {DateTime.Now:HH:mm:ss.ff,-10}");
                
                Console.ForegroundColor = ConsoleColor.DarkCyan;
                Console.WriteLine("================================================================================");
                Console.ForegroundColor = ConsoleColor.White;
                
                Console.WriteLine($"{"LOCATION",-20} | {"SENSOR",-15} | {"READING",-12} | {"STATUS",-10}");
                Console.WriteLine(new string('-', 78));

                foreach (var zone in engine.Compartments)
                {
                    foreach (var sensor in zone.Sensors)
                    {
                        double displayValue = sensor.Value;
                        if (sensor is FlowSensor && displayValue > 0 && displayValue < 50)
                        {
                            // Smoother Math: Fluctuates gently by +/- 0.5 instead of violently jumping
                            displayValue += (rand.NextDouble() - 0.5); 
                        }

                        string unit = sensor is TankLevelSensor ? "%" : (sensor is FlowSensor ? "L/min" : "Wet/Dry");
                        string status = "[ OK ]";
                        ConsoleColor statusColor = ConsoleColor.Green;

                        if ((sensor is FlowSensor && displayValue >= 50) || (sensor is MoistureSensor && displayValue == 1))
                        {
                            status = "[CRITICAL]";
                            statusColor = ConsoleColor.Red;
                        }

                        Console.Write($"{zone.ZoneName,-20} | {sensor.Name,-15} | ");
                        Console.Write($"{displayValue,6:F1} {unit,-5} | ");
                        Console.ForegroundColor = statusColor;
                        
                        // The extra spaces at the end prevent "Visual Tearing" on the screen
                        Console.WriteLine($"{status,-10}   "); 
                        Console.ForegroundColor = ConsoleColor.White;
                    }
                }

                Console.ForegroundColor = ConsoleColor.DarkCyan;
                Console.WriteLine("================================================================================");
                Console.ForegroundColor = ConsoleColor.Yellow;
                
                string pumpStatus = engine.MainBoreholePump.IsRunning ? "ONLINE [PUMPING WATER]" : "STANDBY [OFF]";
                Console.WriteLine($"MAIN BOREHOLE PUMP STATUS: {pumpStatus,-30}");
                Console.ResetColor();
                
                // The new smooth footer animation
                Console.ForegroundColor = ConsoleColor.DarkGray;
                int dotCount = (i % 4);
                string animatedDots = new string('.', dotCount) + new string(' ', 4 - dotCount);
                Console.WriteLine($"\n[ {spinner[i % 4]} ] Syncing data streams{animatedDots} Frame: {i+1}/60   ");

                Thread.Sleep(150); 
            }

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n[TELEMETRY FEED COMPLETED] Returning to Command Center...          ");
            Thread.Sleep(1000);
            Console.Clear();
        }

        // ==========================================
        // UI HELPER: THE LOADING BAR
        // ==========================================
        static void SimulateProcessing(string taskName, int speed)
        {
            Console.Write($"\n[SYSTEM] {taskName} \n[");
            Console.ForegroundColor = ConsoleColor.Cyan;
            for (int i = 0; i < 30; i++)
            {
                Console.Write("\u2588"); // Prints a solid block character
                Thread.Sleep(speed * 2); 
            }
            Console.ResetColor();
            Console.WriteLine("] 100%");
            Thread.Sleep(300); // Slight pause for dramatic effect
        }

        // ==========================================
        // UI HELPER: ACADEMIC HEADER
        // ==========================================
        static void DisplayAcademicHeader()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine("================================================================");
            Console.WriteLine("                 JOSEPH AYO BABALOLA UNIVERSITY                 ");
            Console.WriteLine("================================================================");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine(" NAME:          Alabi Emmanuel                                  ");
            Console.WriteLine(" MATRIC NUMBER: 2403030046                                      ");
            Console.WriteLine(" COURSE CODE:   COS 202                                         ");
            Console.WriteLine(" COURSE TITLE:  Computer Programming II                         ");
            Console.WriteLine(" PROJECT:       Automated IoT Plumbing & Pump Defense Engine    ");
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine("================================================================\n");
            Console.ResetColor();
            
            Console.WriteLine("Press ENTER to initialize the boot sequence...");
            Console.ReadLine();
        }
    }
}