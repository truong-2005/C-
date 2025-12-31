using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Example14
{
    public partial class Form1 : Form
    {
        // ===== CẤU TRÚC CÂU HỎI =====
        class Question
        {
            public string Content;
            public string[] Answers;
            public int Correct;
            public int UserAnswer = -1;
        }

        List<Question> questions = new List<Question>();
        int index = 0;

        public Form1()
        {
            InitializeComponent();
            InitQuestions();
            ShowQuestion();
        }

        // ===== TẠO CÂU HỎI =====
        void InitQuestions()
        {
            questions.Add(new Question
            {
                Content = "1 + 1 = ?",
                Answers = new[] { "1", "2", "3", "4" },
                Correct = 1
            });

            questions.Add(new Question
            {
                Content = "Thủ đô Việt Nam là?",
                Answers = new[] { "HCM", "Đà Nẵng", "Hà Nội", "Cần Thơ" },
                Correct = 2
            });

            questions.Add(new Question
            {
                Content = "C# là ngôn ngữ của?",
                Answers = new[] { "Microsoft", "Google", "Apple", "Facebook" },
                Correct = 0
            });
        }

        // ===== HIỂN THỊ CÂU HỎI =====
        void ShowQuestion()
        {
            var q = questions[index];
            lblQuestion.Text = q.Content;

            rdoA.Text = q.Answers[0];
            rdoB.Text = q.Answers[1];
            rdoC.Text = q.Answers[2];
            rdoD.Text = q.Answers[3];

            rdoA.Checked = rdoB.Checked = rdoC.Checked = rdoD.Checked = false;

            if (q.UserAnswer == 0) rdoA.Checked = true;
            if (q.UserAnswer == 1) rdoB.Checked = true;
            if (q.UserAnswer == 2) rdoC.Checked = true;
            if (q.UserAnswer == 3) rdoD.Checked = true;
        }

        // ===== LƯU ĐÁP ÁN =====
        void SaveAnswer()
        {
            if (rdoA.Checked) questions[index].UserAnswer = 0;
            if (rdoB.Checked) questions[index].UserAnswer = 1;
            if (rdoC.Checked) questions[index].UserAnswer = 2;
            if (rdoD.Checked) questions[index].UserAnswer = 3;
        }

        // ===== NÚT TIẾP =====
        private void btnNext_Click(object sender, EventArgs e)
        {
            SaveAnswer();
            if (index < questions.Count - 1)
            {
                index++;
                ShowQuestion();
            }
        }

        // ===== NÚT QUAY LẠI =====
        private void btnPrev_Click(object sender, EventArgs e)
        {
            SaveAnswer();
            if (index > 0)
            {
                index--;
                ShowQuestion();
            }
        }

        // ===== NỘP BÀI =====
        private void btnSubmit_Click(object sender, EventArgs e)
        {
            SaveAnswer();
            int correct = 0;

            foreach (var q in questions)
                if (q.UserAnswer == q.Correct)
                    correct++;

            double score = (double)correct / questions.Count * 10;

            MessageBox.Show(
                $"Tổng số câu: {questions.Count}\n" +
                $"Số câu đúng: {correct}\n" +
                $"Điểm: {score:F1}",
                "Kết quả"
            );
        }
    }
}
