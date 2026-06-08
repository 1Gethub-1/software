using System;
using System.Windows.Forms;
using BusTicketingSystem.Repositories;
using BusTicketingSystem.Services;
using BusTicketingSystem.Hardware;

namespace BoholBusTicketingApp
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// This is where all DLL components are initialized and registered.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            try
            {
                // ============================================
                // 1. INITIALIZE REPOSITORIES (Data Access)
                // ============================================
                // These repositories handle all data access
                // They connect to data sources (in-memory for now)
                
                IConductorRepository conductorRepository = new ConductorRepository();
                // Contains demo conductors:
                // - C001: Juan Dela Cruz, Route A, Password: 1234
                // - C002: Maria Santos, Route B, Password: 5678
                // - C003: Antonio Lopez, Route C, Password: 9012

                ITicketRepository ticketRepository = new TicketRepository();
                // Stores and retrieves all issued tickets
                // In-memory storage (can be replaced with database)

                IRouteRepository routeRepository = new RouteRepository();
                // Contains pre-defined routes:
                // - Route A: Terminal → Poblacion → San Jose → Tagbilaran
                // - Route B: Terminal → Buenavista → Mansasa → Corella
                // - Route C: Terminal → Loon → Antequera → Panglao

                // ============================================
                // 2. INITIALIZE HARDWARE INTERFACE (DLL)
                // ============================================
                // This is the PrintingMachine DLL
                // It connects to the actual hardware (printer)
                
                IDevice printingMachine = new PrintingMachine();
                // Hardware Status: ONLINE/OFFLINE
                // Can print tickets and track print count

                // ============================================
                // 3. INITIALIZE MAIN SERVICE (Business Logic)
                // ============================================
                // This service contains all business logic
                // It uses repositories and hardware interface
                
                ITicketingService ticketingService = new TicketingService(
                    conductorRepository,      // For conductor authentication
                    ticketRepository,         // For ticket storage
                    routeRepository,          // For route/location data
                    printingMachine           // For printing tickets
                );

                // ============================================
                // 4. START APPLICATION WITH LOGIN FORM
                // ============================================
                // Pass the service to the login form
                // All other forms will receive this service
                
                LoginForm loginForm = new LoginForm(ticketingService);
                Application.Run(loginForm);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Fatal Error: {ex.Message}\n\nDetails: {ex.StackTrace}",
                    "Application Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}
