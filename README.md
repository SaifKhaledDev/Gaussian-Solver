# Gaussian Solver

A C# Windows Forms desktop application designed to solve systems of linear equations using Gaussian Elimination and Gauss-Jordan Elimination.

The application provides an interactive environment where users can enter equations, visualize matrix transformations, and follow each solution step-by-step.

## Features

- **Equation Input:** Enter linear equations, one equation per line.
- **Flexible Dimensions:** Specify the number of equations and variables.
- **Multiple Methods:** Solve systems using Row Echelon Form (REF) and Reduced Row Echelon Form (RREF).
- **Step-by-Step Visualization:** Track every row operation performed on the augmented matrix.
- **Progress Tracking:** Follow the solving process using a step counter and progress bar.
- **Solution Classification:** Determine whether a system has:
  - A unique solution.
  - Infinitely many solutions.
  - No solution.
- **Matrix Analysis:** Display coefficient rank and augmented matrix rank.
- **Variable Values:** Display calculated variable values when a unique solution exists.
- **Sample Systems:** Load predefined examples to explore different solution types.

## Technologies Used

- C#
- .NET 8
- Windows Forms
- Visual Studio
- Gaussian Elimination
- Gauss-Jordan Elimination
- Linear Algebra

## Requirements

- Windows Operating System.
- .NET 8 SDK.
- Visual Studio 2022 or a compatible IDE.

## Getting Started

### 1. Clone the Repository

```bash
git clone https://github.com/SaifKhaledDev/Gaussian-Solver.git
```

### 2. Open the Project

Navigate to the project directory and open:

```text
Gaussian Solver.csproj
```

Using Visual Studio.

### 3. Run the Application

Alternatively, run the following command from the project directory:

```powershell
dotnet run --project "Gaussian Solver.csproj"
```

## Equation Input Format

Enter one linear equation per line.

Supported variables include `x`, `y`, and `z`.

Use a period (`.`) as the decimal separator.

### Example

```text
x + 2y + 3z = 9
2x - y + z = 8
3x - z = 3
```

The application processes the equations and displays the corresponding augmented matrix and solution steps.

## Project Structure

```text
Gaussian-Solver/
│
├── Properties/
├── Resources/
├── Program.cs
├── Form1.cs
├── Form1.Designer.cs
├── Gaussian Solver.csproj
├── .gitignore
└── README.md
```

*Note: The structure above is illustrative. Actual files and folders depend on the project implementation.*

## Team Information


| No. | Team Member |
|:---:|---|
| 1 | Saif Khaled Gamal Ali |
| 2 | Soheil Mahmoud El-Shehat |
| 3 | Sohaila Ahmed Mahmoud  |
| 4 | Sara Wael Khalil  |
| 5 | Sondos Mohamed Gamal |

## Project Goals

This project demonstrates the practical application of Linear Algebra concepts through software development.

It aims to simplify solving linear systems and help users understand Gaussian Elimination and Gauss-Jordan operations through an interactive graphical interface.

---

