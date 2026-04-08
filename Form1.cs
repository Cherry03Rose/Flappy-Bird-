using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;


namespace Flappy_Bird_Window_Form
{
    public partial class Form1 : Form
    {
        // Game variables
        int pipeSpeed = 8;
        int gravity = 10;
        int score = 0;
        int highScore = 0;
        bool gameOver = false;
        bool gameStarted = false;
        bool showTitle = true; // show title before first start

        public Form1()
        {
            InitializeComponent();
            KeyPreview = true;          // allow key events
            DoubleBuffered = true;      // smoother graphics
        }

        private void Form1_Load(object sender, EventArgs e)
        {

            // Hook up RoundButton click events
            startButton.Click += startButton_Click;
            restartButton.Click += restartButton_Click;

            // Initial UI setup
            startButton.Visible = true;
            restartButton.Visible = false;
            gameOverText.Visible = false;
            gameOverPanel.Visible = false;

            lblFinalScore.Text = "0";
            lblBestFinal.Text = "0";
            highScoreLabel.Text = "BEST";

            gameTimer.Stop();

            // Correct background layering
            pipeTop.BringToFront();
            pipeBottom.BringToFront();
            ground.BringToFront();

            // Bird and UI on top
            flappyBird.BringToFront();
            startButton.BringToFront();
            restartButton.BringToFront();
            gameOverPanel.BringToFront();
            highScoreLabel.BringToFront();

            // Draw title before first game
            this.Paint += (s, e2) => DrawGradientTitle(e2.Graphics);
            this.Invalidate();
        }

        private void gameTimerEvent(object sender, EventArgs e)
        {
            if (!gameStarted) return;

            // Bird movement
            flappyBird.Top += gravity;

            // Move pipes
            pipeBottom.Left -= pipeSpeed;
            pipeTop.Left -= pipeSpeed;

            lblFinalScore.Text = score.ToString();

            // Reset pipes when off screen
            if (pipeBottom.Left < -80)
            {
                pipeBottom.Left = 800;
                score++;
            }
            if (pipeTop.Left < -95)
            {
                pipeTop.Left = 950;
                score++;
            }

            // Increase speed by score
            if (score >= 30) pipeSpeed = 14;
            else if (score >= 20) pipeSpeed = 12;
            else if (score >= 10) pipeSpeed = 10;
            else pipeSpeed = 8;

            // Check for collision
            if (flappyBird.Bounds.IntersectsWith(pipeBottom.Bounds) ||
                flappyBird.Bounds.IntersectsWith(pipeTop.Bounds) ||
                flappyBird.Bounds.IntersectsWith(ground.Bounds) ||
                flappyBird.Top < -25)
            {
                EndGame();
            }

            Invalidate(); // refresh screen
        }

        // Key press (jump)
        private void gamekeyisdown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space && gameStarted && !gameOver)
                gravity = -12;
        }

        // Key release (fall)
        private void gamekeyisup(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space && gameStarted && !gameOver)
                gravity = 10;
        }

        // Button events
        private void startButton_Click(object sender, EventArgs e) => StartGame();
        private void restartButton_Click(object sender, EventArgs e) => RestartGame();

        // Start new game
        private void StartGame()
        {
            showTitle = false; // hide title once game starts

            startButton.Visible = false;
            restartButton.Visible = false;
            gameOverText.Visible = false;
            gameOverPanel.Visible = false;

            score = 0;
            gameOver = false;
            gameStarted = true;

            ResetPositions();

            lblFinalScore.Text = "0";
            lblBestFinal.Text = highScore.ToString();

            gameTimer.Start();
            Focus();
            Invalidate();
        }

        // Restart after game over
        private void RestartGame()
        {
            if (score > highScore)
                highScore = score;

            score = 0;
            pipeSpeed = 8;
            gravity = 10;
            gameOver = false;
            gameStarted = true;

            ResetPositions();

            lblFinalScore.Text = "0";
            lblBestFinal.Text = highScore.ToString();

            gameOverText.Visible = false;
            restartButton.Visible = false;
            gameOverPanel.Visible = false;

            gameTimer.Start();
            Focus();
            Invalidate();
        }

        // Reset object positions
        private void ResetPositions()
        {
            flappyBird.Top = 200;
            pipeTop.Left = 500;
            pipeBottom.Left = 800;
        }

        // Game over behavior
        private void EndGame()
        {
            gameTimer.Stop();
            gameOver = true;
            gameStarted = false;

            if (score > highScore)
                highScore = score;

            lblFinalScore.Text = score.ToString();
            lblBestFinal.Text = highScore.ToString();

            gameOverText.Visible = true;
            restartButton.Visible = true;
            gameOverPanel.Visible = true;

            gameOverPanel.BringToFront();
            gameOverText.BringToFront();
            restartButton.BringToFront();

            Invalidate();
        }

        // Draw title before game starts
        private void DrawGradientTitle(Graphics g)
        {
            if (!showTitle) return;

            string title = "FLAPPY BIRD";
            string subtitle = "FLY HIGH!";

            using (Font titleFont = new Font("Luckiest Guy", 56, FontStyle.Bold, GraphicsUnit.Pixel))
            using (Font subtitleFont = new Font("Luckiest Guy", 46, FontStyle.Bold, GraphicsUnit.Pixel))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;

                // Center title
                SizeF titleSize = g.MeasureString(title, titleFont);
                float titleX = (ClientSize.Width - titleSize.Width) / 2;
                float titleY = 60;

                Rectangle titleRect = new Rectangle((int)titleX, (int)titleY, (int)titleSize.Width, (int)titleSize.Height);

                using (LinearGradientBrush gradientBrush = new LinearGradientBrush(
                    titleRect,
                    Color.FromArgb(150, 220, 255),
                    Color.FromArgb(255, 150, 220),
                    LinearGradientMode.Vertical))
                using (GraphicsPath titlePath = new GraphicsPath())
                {
                    titlePath.AddString(title, titleFont.FontFamily, (int)titleFont.Style, titleFont.Size,
                        new PointF(titleX, titleY), StringFormat.GenericDefault);

                    using (Pen outline = new Pen(Color.FromArgb(20, 20, 60), 10) { LineJoin = LineJoin.Round })
                        g.DrawPath(outline, titlePath);

                    g.FillPath(gradientBrush, titlePath);
                }

                // Subtitle below
                SizeF subSize = g.MeasureString(subtitle, subtitleFont);
                float subX = (ClientSize.Width - subSize.Width) / 2;
                float subY = titleY + titleSize.Height - 10;

                Rectangle subRect = new Rectangle((int)subX, (int)subY, (int)subSize.Width, (int)subSize.Height);

                using (LinearGradientBrush subBrush = new LinearGradientBrush(
                    subRect,
                    Color.FromArgb(255, 190, 240),
                    Color.FromArgb(255, 120, 200),
                    LinearGradientMode.Vertical))
                using (GraphicsPath subPath = new GraphicsPath())
                {
                    subPath.AddString(subtitle, subtitleFont.FontFamily, (int)subtitleFont.Style, subtitleFont.Size,
                        new PointF(subX, subY), StringFormat.GenericDefault);

                    using (Pen outline = new Pen(Color.FromArgb(20, 20, 60), 8) { LineJoin = LineJoin.Round })
                        g.DrawPath(outline, subPath);

                    g.FillPath(subBrush, subPath);
                }
            }
        }

        // Draw score while playing
        private void DrawScore(Graphics g)
        {
            if (!gameStarted) return;

            using (Font scoreFont = new Font("Luckiest Guy", 42, FontStyle.Bold))
            using (SolidBrush brush = new SolidBrush(Color.White))
            using (Pen outline = new Pen(Color.Black, 5) { LineJoin = LineJoin.Round })
            {
                string text = score.ToString();
                SizeF size = g.MeasureString(text, scoreFont);
                float x = (ClientSize.Width - size.Width) / 2;
                float y = 50;

                using (GraphicsPath path = new GraphicsPath())
                {
                    path.AddString(text, scoreFont.FontFamily, (int)scoreFont.Style, scoreFont.Size,
                        new PointF(x, y), StringFormat.GenericDefault);
                    g.DrawPath(outline, path);
                    g.FillPath(brush, path);
                }
            }
        }

        // Draw overlay + score
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            // Slight dark overlay before start
            if (showTitle)
            {
                using (SolidBrush overlay = new SolidBrush(Color.FromArgb(70, 0, 0, 0)))
                    e.Graphics.FillRectangle(overlay, this.ClientRectangle);
            }

            DrawScore(e.Graphics);
        }

        // Empty click events (safe to delete if unused)
        private void flappyBird_Click(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void highScoreLabel_Click(object sender, EventArgs e) { }
        private void gameOverText_Click(object sender, EventArgs e) { }
    }
}
