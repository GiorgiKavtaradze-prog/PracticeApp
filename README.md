# 🚀 Practice - Algorithm & String Processing Challenges

A modern C# console application featuring a comprehensive collection of **string manipulation** and **algorithm challenges**. Perfect for practice, interviews, and learning core programming concepts.

## ✨ Features

This project implements 9 core algorithmic challenges:

| # | Challenge | Description |
|---|-----------|-------------|
| 1️⃣ | **First Unique Character** | Find the first non-repeating character in a string |
| 2️⃣ | **Sentence Part Counter** | Count specific parts or elements in sentences |
| 3️⃣ | **Third Unique Maximum** | Identify the third largest unique number |
| 4️⃣ | **Repeated Substring** | Detect if a string contains repeated patterns |
| 5️⃣ | **Anagram Checker** | Verify if two strings are anagrams |
| 6️⃣ | **Reverse Vowels** | Reverse only vowels in a string |
| 7️⃣ | **Longest Palindrome** | Find the longest palindromic substring |
| 8️⃣ | **Most Frequent Element** | Determine the most common element in a collection |
| 9️⃣ | **Average Word Length** | Calculate average length of words |

## 🏗️ Project Structure

```
Practice/
├── README.md                          # Root documentation
├── Pratcice/
│   ├── Pratcice.slnx                 # Visual Studio solution
│   ├── PratciceApp/
│   │   ├── Program.cs                # Main entry point
│   │   ├── PratciceApp.csproj        # Project file
│   │   ├── InputHelper.cs            # Input utilities
│   │   ├── [Algorithm Classes]
│   │   └── bin/                      # Compiled output
│   └── README.md
```

## 🛠️ Tech Stack

- **Language**: C# 10+
- **Framework**: .NET 10.0
- **Runtime**: Console Application
- **IDE**: Visual Studio / VS Code

## 🚀 Quick Start

### Prerequisites
- [.NET SDK 10.0+](https://dotnet.microsoft.com/download)
- Visual Studio 2022+ or VS Code with C# extension

### Build & Run

```bash
# Navigate to project directory
cd Pratcice/PratciceApp

# Build the project
dotnet build

# Run the application
dotnet run

# Or run in Release mode
dotnet run --configuration Release
```

## 📚 Algorithm Details

### Challenge Complexity

Each challenge involves:
- ✅ Input validation
- ✅ Core algorithm implementation
- ✅ Edge case handling
- ✅ Interactive user input

### Example Usage

The `Program.cs` sequentially runs all 9 challenges:

```csharp
FirstUniqueCharacterFinder.Run();
SentencePartCounter.Run();
ThirdUniqueMaxFinder.Run();
// ... and more
```

Each class implements its own `Run()` method with complete logic.

## 🔧 Project Organization

### Core Classes
- **InputHelper.cs** - Utility methods for user input
- **[Algorithm].cs** - Individual challenge implementations

### Time Complexity Reference
- String operations: O(n) - O(n²)
- Sorting operations: O(n log n)
- Hash-based searches: O(n) average

## 💡 Learning Outcomes

This project reinforces:
- String manipulation techniques
- Algorithm design patterns
- Data structure usage (Arrays, HashMaps, Sets)
- Problem-solving approaches
- C# language features

## 🎯 Use Cases

- 📖 **Interview Preparation** - Classic coding challenge practice
- 🎓 **Educational** - Learn algorithm patterns
- 💼 **Portfolio Project** - Demonstrate coding skills
- 🔄 **Code Review** - Study clean code practices

## 📝 Sample Challenge: First Unique Character

```
Input: "leetcode"
Output: 'l'

Input: "loveleetcode"
Output: 'v'

Input: "aabb"
Output: '-1' (no unique character)
```

## 🤝 Contributing

Extend this project by:
1. Adding new algorithm challenges
2. Optimizing existing solutions
3. Adding comprehensive test cases
4. Improving documentation

## 📄 License

Open source - feel free to use for learning and practice.

---

**Last Updated**: 2026  
**Version**: 1.0.0  
**Status**: Active Development ✨
