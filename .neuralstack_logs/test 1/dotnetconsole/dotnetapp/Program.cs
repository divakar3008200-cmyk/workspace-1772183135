using System;
using System.Collections.Generic;
using System.Linq;
using dotnetapp.Models;

namespace dotnetapp
{
    public class Program
    {
        // Static list acting as in-memory data store
        public static List<Transport> transports = new List<Transport>();
        private static int nextId = 1;

        public static void Main(string[] args)
        {
            bool exit = false;
            while (!exit)
            {
                Console.WriteLine("\n--- Transport Management ---");
                Console.WriteLine("1. Create Transport");
                Console.WriteLine("2. List All Transports");
                Console.WriteLine("3. Get Transport By ID");
                Console.WriteLine("4. Update Transport");
                Console.WriteLine("5. Delete Transport");
                Console.WriteLine("6. Exit");
                Console.Write("Choose an option: ");

                string input = Console.ReadLine();
                switch (input)
                {
                    case "1":
                        CreateTransportInteractive();
                        break;
                    case "2":
                        ListAllTransports();
                        break;
                    case "3":
                        GetTransportByIdInteractive();
                        break;
                    case "4":
                        UpdateTransportInteractive();
                        break;
                    case "5":
                        DeleteTransportInteractive();
                        break;
                    case "6":
                        exit = true;
                        break;
                    default:
                        Console.WriteLine("Invalid option. Try again.");
                        break;
                }
            }
        }

        // CRUD methods - public for reflection-based tests
        public static Transport CreateTransport(Transport t)
        {
            t.TransportID = nextId++;
            transports.Add(t);
            Console.WriteLine($"Transport created with ID: {t.TransportID}");
            return t;
        }

        public static List<Transport> GetAllTransports()
        {
            return transports.ToList();
        }

        public static Transport GetTransportById(int id)
        {
            return transports.FirstOrDefault(x => x.TransportID == id);
        }

        public static bool UpdateTransport(Transport t)
        {
            var existing = GetTransportById(t.TransportID);
            if (existing == null) return false;
            existing.VehicleNumber = t.VehicleNumber;
            existing.DriverName = t.DriverName;
            existing.VehicleType = t.VehicleType;
            existing.Capacity = t.Capacity;
            existing.Status = t.Status;
            Console.WriteLine($"Transport with ID {t.TransportID} updated.");
            return true;
        }

        public static bool DeleteTransport(int id)
        {
            var existing = GetTransportById(id);
            if (existing == null) return false;
            transports.Remove(existing);
            Console.WriteLine($"Transport with ID {id} deleted.");
            return true;
        }

        // Interactive helpers
        public static void CreateTransportInteractive()
        {
            try
            {
                var t = new Transport();
                Console.Write("Vehicle Number: ");
                t.VehicleNumber = Console.ReadLine();
                Console.Write("Driver Name: ");
                t.DriverName = Console.ReadLine();
                Console.Write("Vehicle Type: ");
                t.VehicleType = Console.ReadLine();
                Console.Write("Capacity: ");
                t.Capacity = int.Parse(Console.ReadLine() ?? "0");
                Console.Write("Status: ");
                t.Status = Console.ReadLine();
                CreateTransport(t);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        public static void ListAllTransports()
        {
            if (!transports.Any())
            {
                Console.WriteLine("No transports found.");
                return;
            }
            foreach (var t in transports)
            {
                Console.WriteLine($"ID: {t.TransportID}, Vehicle: {t.VehicleNumber}, Driver: {t.DriverName}, Type: {t.VehicleType}, Capacity: {t.Capacity}, Status: {t.Status}");
            }
        }

        public static void GetTransportByIdInteractive()
        {
            Console.Write("Enter ID: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                var t = GetTransportById(id);
                if (t == null) Console.WriteLine("Transport not found.");
                else Console.WriteLine($"ID: {t.TransportID}, Vehicle: {t.VehicleNumber}, Driver: {t.DriverName}, Type: {t.VehicleType}, Capacity: {t.Capacity}, Status: {t.Status}");
            }
            else Console.WriteLine("Invalid ID.");
        }

        public static void UpdateTransportInteractive()
        {
            Console.Write("Enter ID to update: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                var existing = GetTransportById(id);
                if (existing == null) { Console.WriteLine("Transport not found."); return; }
                Console.Write($"Vehicle Number ({existing.VehicleNumber}): ");
                var vn = Console.ReadLine(); if (!string.IsNullOrEmpty(vn)) existing.VehicleNumber = vn;
                Console.Write($"Driver Name ({existing.DriverName}): ");
                var dn = Console.ReadLine(); if (!string.IsNullOrEmpty(dn)) existing.DriverName = dn;
                Console.Write($"Vehicle Type ({existing.VehicleType}): ");
                var vt = Console.ReadLine(); if (!string.IsNullOrEmpty(vt)) existing.VehicleType = vt;
                Console.Write($"Capacity ({existing.Capacity}): ");
                var cap = Console.ReadLine(); if (!string.IsNullOrEmpty(cap)) existing.Capacity = int.Parse(cap);
                Console.Write($"Status ({existing.Status}): ");
                var st = Console.ReadLine(); if (!string.IsNullOrEmpty(st)) existing.Status = st;
                UpdateTransport(existing);
            }
            else Console.WriteLine("Invalid ID.");
        }

        public static void DeleteTransportInteractive()
        {
            Console.Write("Enter ID to delete: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                if (!DeleteTransport(id)) Console.WriteLine("Transport not found.");
            }
            else Console.WriteLine("Invalid ID.");
        }
    }
}
