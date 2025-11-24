# Blueprint Garments – Abstract Classes & Inheritance (C#)

This project demonstrates the use of **abstract classes**, **inheritance**, and **polymorphism** in C#.  
It models a clothing company — *Blueprint Garments* — and organizes its products into three major categories:

- **Trend Setting Garments**
- **Climate Control Garments**
- **Sports Garments**

Each category implements custom logic for:
- Sales distribution (A, B, C zones)
- Materials (fabrics)
- Common wears

---

## 📘 Features

### ✔ Abstract Class: `Clothing`
Defines the structure for:
- `Sales()`
- `Materials()`
- `CommonWear()`

### ✔ Inherited Classes
Each class extends the Clothing class and implements all abstract methods:
- `TrendSetting`
- `ClimateControl`
- `Sports`

### ✔ Main Program
The `Main()` method displays:
- Sales categories per garment class  
- Materials/fabrics used  
- Common wears list  

---

## 🏗 Project Structure

/BlueprintGarments
│
├── Clothing.cs # Abstract base class
├── TrendSetting.cs # Inherits Clothing
├── ClimateControl.cs # Inherits Clothing
├── Sports.cs # Inherits Clothing
├── Program.cs # Entry point
└── README.md # Project documentation


---

## 🚀 How to Run the Project

1. Clone the repository:
   ```bash
   git clone https://github.com/preshstoner/ClothingBrandAnaysis.git
   Open the project folder in Visual Studio or any C# compatible IDE.

Build & run:

dotnet run

🧠 Concepts Demonstrated

Object-Oriented Programming (OOP)

Abstract classes

Method overriding

Inheritance chains

Polymorphism

Category-based data modeling

🤝 Contributing

Contributions are welcome!
If you’d like to improve the project:

Fork the repository

Create a new branch:

git checkout -b feature-branch


Commit your changes

Push and open a pull request

📄 License

This project is open-source under the MIT License.

✨ Author

NBA
A developer passionate about C# programming and clean OOP design.

⭐ Feedback

If you find this project helpful, please ⭐ the repo!
It helps others discover it and motivates future improvements.


---

If you want, I can also:

✅ create a **logo** for your repo  
✅ generate a **GIF demo** of the console output  
✅ build a **more advanced version** of this project (menus, UI, CSV export, database storage)  

Just tell me — I’m here with warmth, support, and all the help you need ❤️
