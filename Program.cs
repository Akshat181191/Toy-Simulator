// Import necessary system libraries for input/output operations and file handling
using System;
using System.IO;

// Define the main namespace (container) for our toy robot simulator
namespace ToyRobotSimulator
{
    /// <summary>
    /// Enum defines the four cardinal directions the robot can face
    /// Think of this like a compass - North, East, South, West
    /// </summary>
    public enum Direction
    {
        NORTH,  // Robot faces towards the top of the table
        EAST,   // Robot faces towards the right side of the table
        SOUTH,  // Robot faces towards the bottom of the table
        WEST    // Robot faces towards the left side of the table
    }

    /// <summary>
    /// Position class represents a coordinate point on the 5x5 table
    /// X = horizontal position (0-4, left to right)
    /// Y = vertical position (0-4, bottom to top)
    /// </summary>
    public class Position
    {
        public int X { get; set; }  // Horizontal coordinate (column)
        public int Y { get; set; }  // Vertical coordinate (row)

        /// <summary>
        /// Constructor - creates a new position with given X and Y coordinates
        /// </summary>
        /// <param name="x">Horizontal position (0-4)</param>
        /// <param name="y">Vertical position (0-4)</param>
        public Position(int x, int y)
        {
            X = x;  // Set the horizontal position
            Y = y;  // Set the vertical position
        }
    }

    /// <summary>
    /// Robot class represents the toy robot with all its behaviors
    /// This is the "brain" of the robot that knows where it is and what it can do
    /// </summary>
    public class Robot
    {
        // Private fields - internal data that only the robot can access directly
        private Position? _position;        // Current position on table (null if not placed)
        private Direction _direction;       // Which way the robot is facing
        private readonly int _tableWidth = 5;   // Table is 5 units wide (0-4)
        private readonly int _tableHeight = 5;  // Table is 5 units tall (0-4)

        /// <summary>
        /// Property to check if the robot has been placed on the table
        /// Returns true if robot is on table, false if not placed yet
        /// </summary>
        public bool IsPlaced => _position != null;

        /// <summary>
        /// Attempts to place the robot at a specific position and direction
        /// </summary>
        /// <param name="x">Horizontal position to place robot (0-4)</param>
        /// <param name="y">Vertical position to place robot (0-4)</param>
        /// <param name="direction">Which direction robot should face</param>
        /// <returns>True if placement successful, false if position is invalid</returns>
        public bool Place(int x, int y, Direction direction)
        {
            // Check if the requested position is within table boundaries
            if (IsValidPosition(x, y))
            {
                _position = new Position(x, y);  // Create new position object
                _direction = direction;          // Set which way robot faces
                return true;  // Success! Robot is now placed on table
            }
            return false;  // Failed - position was outside table boundaries
        }

        /// <summary>
        /// Moves the robot one step forward in the direction it's currently facing
        /// </summary>
        /// <returns>True if move successful, false if robot not placed or would fall off</returns>
        public bool Move()
        {
            // Can't move if robot hasn't been placed on table yet
            if (!IsPlaced) return false;

            // Calculate where robot would be after moving forward
            var newPosition = GetNextPosition();
            
            // Check if the new position would be valid (not off the table)
            if (IsValidPosition(newPosition.X, newPosition.Y))
            {
                _position = newPosition;  // Update robot's position
                return true;  // Move successful
            }
            return false;  // Move blocked - would fall off table
        }

        /// <summary>
        /// Rotates the robot 90 degrees to the left (counter-clockwise)
        /// Think of it like turning your body left while staying in the same spot
        /// </summary>
        /// <returns>True if turn successful, false if robot not placed</returns>
        public bool TurnLeft()
        {
            // Can't turn if robot hasn't been placed on table yet
            if (!IsPlaced) return false;

            // Change direction based on current facing direction
            // This is like a compass rotation: N→W→S→E→N
            _direction = _direction switch
            {
                Direction.NORTH => Direction.WEST,   // North becomes West
                Direction.WEST => Direction.SOUTH,   // West becomes South
                Direction.SOUTH => Direction.EAST,   // South becomes East
                Direction.EAST => Direction.NORTH,   // East becomes North
                _ => _direction  // Default case (shouldn't happen)
            };
            return true;  // Turn successful
        }

        /// <summary>
        /// Rotates the robot 90 degrees to the right (clockwise)
        /// Think of it like turning your body right while staying in the same spot
        /// </summary>
        /// <returns>True if turn successful, false if robot not placed</returns>
        public bool TurnRight()
        {
            // Can't turn if robot hasn't been placed on table yet
            if (!IsPlaced) return false;

            // Change direction based on current facing direction
            // This is like a compass rotation: N→E→S→W→N
            _direction = _direction switch
            {
                Direction.NORTH => Direction.EAST,   // North becomes East
                Direction.EAST => Direction.SOUTH,   // East becomes South
                Direction.SOUTH => Direction.WEST,   // South becomes West
                Direction.WEST => Direction.NORTH,   // West becomes North
                _ => _direction  // Default case (shouldn't happen)
            };
            return true;  // Turn successful
        }

        /// <summary>
        /// Reports the robot's current position and direction as a string
        /// Format: "X,Y,DIRECTION" (example: "2,3,NORTH")
        /// </summary>
        /// <returns>Position string if robot placed, null if not placed</returns>
        public string? Report()
        {
            // Can't report if robot hasn't been placed on table yet
            if (!IsPlaced) return null;
            
            // Return formatted string with X coordinate, Y coordinate, and direction
            return $"{_position!.X},{_position.Y},{_direction}";
        }

        /// <summary>
        /// Calculates what the robot's next position would be if it moved forward
        /// This doesn't actually move the robot, just calculates the potential position
        /// </summary>
        /// <returns>The position robot would move to</returns>
        private Position GetNextPosition()
        {
            // Safety check - if no current position, return origin
            if (_position == null) return new Position(0, 0);

            // Calculate next position based on current direction
            return _direction switch
            {
                Direction.NORTH => new Position(_position.X, _position.Y + 1), // Move up
                Direction.SOUTH => new Position(_position.X, _position.Y - 1), // Move down
                Direction.EAST => new Position(_position.X + 1, _position.Y),  // Move right
                Direction.WEST => new Position(_position.X - 1, _position.Y),  // Move left
                _ => _position  // Default case - no movement
            };
        }

        /// <summary>
        /// Checks if a given X,Y coordinate is within the table boundaries
        /// Table is 5x5, so valid coordinates are 0,1,2,3,4 for both X and Y
        /// </summary>
        /// <param name="x">Horizontal coordinate to check</param>
        /// <param name="y">Vertical coordinate to check</param>
        /// <returns>True if position is valid, false if outside table</returns>
        private bool IsValidPosition(int x, int y)
        {
            // Check all boundary conditions:
            // x >= 0: not off left edge
            // x < _tableWidth: not off right edge (less than 5)
            // y >= 0: not off bottom edge  
            // y < _tableHeight: not off top edge (less than 5)
            return x >= 0 && x < _tableWidth && y >= 0 && y < _tableHeight;
        }
    }

    /// <summary>
    /// RobotSimulator class handles command input and controls the robot
    /// This is like the "remote control" for the robot
    /// </summary>
    public class RobotSimulator
    {
        // The robot instance that this simulator controls
        private readonly Robot _robot;

        /// <summary>
        /// Constructor - creates a new robot simulator with a new robot
        /// </summary>
        public RobotSimulator()
        {
            _robot = new Robot();  // Create a new robot to control
        }

        /// <summary>
        /// Processes a single command string and executes the appropriate robot action
        /// </summary>
        /// <param name="command">Command string (like "PLACE 1,2,NORTH" or "MOVE")</param>
        public void ExecuteCommand(string command)
        {
            // Ignore empty, null, or whitespace-only commands
            if (string.IsNullOrWhiteSpace(command)) return;

            // Split command into parts (separating by spaces)
            // Example: "PLACE 1,2,NORTH" becomes ["PLACE", "1,2,NORTH"]
            var parts = command.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
            
            // Get the main command word and convert to uppercase for consistency
            var commandType = parts[0].ToUpper();

            // Execute the appropriate action based on command type
            switch (commandType)
            {
                case "PLACE":
                    // Handle PLACE command with coordinates and direction
                    ExecutePlaceCommand(parts);
                    break;
                case "MOVE":
                    // Move robot forward one step
                    _robot.Move();
                    break;
                case "LEFT":
                    // Turn robot left (counter-clockwise)
                    _robot.TurnLeft();
                    break;
                case "RIGHT":
                    // Turn robot right (clockwise)
                    _robot.TurnRight();
                    break;
                case "REPORT":
                    // Get robot's current position and print it
                    var report = _robot.Report();
                    if (report != null)  // Only print if robot is placed
                    {
                        Console.WriteLine(report);
                    }
                    break;
                // If command doesn't match any known commands, it's ignored
            }
        }

        /// <summary>
        /// Processes a PLACE command specifically
        /// Expected format: "PLACE X,Y,DIRECTION" (example: "PLACE 1,2,NORTH")
        /// </summary>
        /// <param name="parts">Command split into parts</param>
        private void ExecutePlaceCommand(string[] parts)
        {
            // PLACE command should have exactly 2 parts: ["PLACE", "X,Y,DIRECTION"]
            if (parts.Length != 2) return;

            // Split the parameters by comma: "1,2,NORTH" becomes ["1", "2", "NORTH"]
            var parameters = parts[1].Split(',');
            
            // Should have exactly 3 parameters: X, Y, and Direction
            if (parameters.Length != 3) return;

            // Try to parse the parameters
            // int.TryParse converts string to number (returns true if successful)
            // Enum.TryParse converts string to Direction enum (returns true if successful)
            if (int.TryParse(parameters[0], out int x) &&           // Parse X coordinate
                int.TryParse(parameters[1], out int y) &&           // Parse Y coordinate
                Enum.TryParse<Direction>(parameters[2].ToUpper(), out Direction direction)) // Parse direction
            {
                // All parameters parsed successfully - attempt to place robot
                _robot.Place(x, y, direction);
            }
            // If parsing fails, command is ignored (invalid format)
        }

        /// <summary>
        /// Runs the simulator in interactive mode where user types commands
        /// </summary>
        public void RunInteractiveMode()
        {
            // Display welcome message and instructions
            Console.WriteLine("Toy Robot Simulator");
            Console.WriteLine("Commands: PLACE X,Y,F | MOVE | LEFT | RIGHT | REPORT | EXIT");
            Console.WriteLine("Example: PLACE 0,0,NORTH");
            Console.WriteLine();

            // Keep reading user input until they type EXIT or close the program
            string? input;
            while ((input = Console.ReadLine()) != null)
            {
                // Check if user wants to exit
                if (input.ToUpper() == "EXIT")
                    break;

                // Process the command they entered
                ExecuteCommand(input);
            }
        }

        /// <summary>
        /// Runs commands from a text file instead of user input
        /// </summary>
        /// <param name="filePath">Path to the file containing commands</param>
        public void RunFromFile(string filePath)
        {
            try
            {
                // Read all lines from the file
                var lines = File.ReadAllLines(filePath);
                
                // Execute each line as a command
                foreach (var line in lines)
                {
                    ExecuteCommand(line);
                }
            }
            catch (FileNotFoundException)
            {
                // Handle case where file doesn't exist
                Console.WriteLine($"File not found: {filePath}");
            }
            catch (Exception ex)
            {
                // Handle any other file reading errors
                Console.WriteLine($"Error reading file: {ex.Message}");
            }
        }
    }

    /// <summary>
    /// Program class contains the Main method - this is where the application starts
    /// </summary>
    class Program
    {
        /// <summary>
        /// Main method - the entry point of the application
        /// This is the first method that runs when you start the program
        /// </summary>
        /// <param name="args">Command line arguments passed to the program</param>
        static void Main(string[] args)
        {
            // Create a new robot simulator instance
            var simulator = new RobotSimulator();

            // Check if any command line arguments were provided
            if (args.Length > 0)
            {
                // Check for special test argument
                if (args[0].ToLower() == "--test" || args[0].ToLower() == "-t")
                {
                    // Run comprehensive border tests to validate all edge cases
                    ToyRobotSimulator.Tests.BorderTestCases.RunAllTests();
                    return;  // Exit after running tests
                }
                else
                {
                    // First argument is treated as a filename - run commands from file
                    simulator.RunFromFile(args[0]);
                }
            }
            else
            {
                // No arguments provided - run in interactive mode
                Console.WriteLine("Toy Robot Simulator");
                Console.WriteLine("Commands: PLACE X,Y,F | MOVE | LEFT | RIGHT | REPORT | EXIT");
                Console.WriteLine("Special: Use --test or -t to run comprehensive border tests");
                Console.WriteLine("Example: PLACE 0,0,NORTH");
                Console.WriteLine();
                
                // Start interactive mode where user can type commands
                simulator.RunInteractiveMode();
            }
        }
    }
}
