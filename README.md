🔡 LetterByLetter
⏱️ Animated Letter Display – C# WinForms Project

LetterByLetter is a simple and visually engaging C# WinForms application that displays a text string one character at a time using a timer.
It’s a great example for beginners learning about timers, string indexing, and UI updates in Windows Forms.

🚀 Features

⏱️ Displays letters one-by-one using a Timer

🔠 Customizable string to animate

🎯 Very simple and clean code structure

🖥️ Ideal for learning WinForms basics

🧠 How It Works

The string IAMBEHSARASOULI is stored in a variable.

The timer triggers on every tick.

On each tick, the next character is displayed on a label.

Pressing the button starts the animation.
![LetterByLetter](https://github.com/user-attachments/assets/e12ba1ef-6b3d-49db-84f1-3e6016a3989f)


🧩 Core Code
string array = "IAMBEHSARASOULI";
int i = 0;

private void timer1_Tick(object sender, EventArgs e)
{
    label1.Text = array[i].ToString();
    i++;
}

private void button1_Click(object sender, EventArgs e)
{
    timer1.Enabled = true;
}

🛠 Technologies Used

C#

.NET Framework / .NET (your version)

Windows Forms

📌 Notes

You can easily replace the string with your own text.

For longer strings, consider adding a check to stop the timer when it reaches the end.

🤝 Contributing

Feel free to submit Issues or Pull Requests to improve or expand the project.

⭐ Support

If you enjoyed this project, consider giving the repository a star ⭐!
