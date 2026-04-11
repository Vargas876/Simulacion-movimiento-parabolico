using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace taller_2_simulacion_movimiento_parabolico
{
    public partial class Form1 : Form
    {
        private Form2 backForm;

        // Movement variables
        int startMouseX, startMouseY;
        bool isDragging = false;
        int deltaX, deltaY;
        int initialBulletX, initialBulletY, newX, newY;
        double trajectoryX0, trajectoryY0;
        double velocityX, velocityY;
        double gravity = 9.8;
        double t = 0;
        bool stopped = false;

        // Bounce variables
        private int bounceCount = 0;
        private double coefficientOfRestitution = 0.6; // Reducido a 0.6 para 40% de pérdida
        private bool bouncingLeft = false;
        private bool targetHit = false; // Indica si ya rebotó en el objetivo
        private List<string> currentBounceData = new List<string>();

        // Information DAta Grid Variables
        private double maxHeight = 0;
        private double maxX = 0;
        private double maxY = 0;
        private double finalVelocityX = 0;
        private double finalVelocityY = 0;
        private double maxVelocity = 0;
        private double vXMaxHeight = 0;
        private double vYMaxHeight = 0;
        private double totalTime = 0;
        private int score = 0;
        private List<double> bounceTimes = new List<double>();
        private List<Point> trajectoryPoints = new List<Point>();
        private Pen trajectoryPen = new Pen(Color.Red, 2);

        // Information Data Grid
        private List<LaunchData> savedLaunches = new List<LaunchData>();
        private int currentLaunchNumber = 1;
        private List<Point> displayedTrajectory = new List<Point>();
        private bool showingSavedTrajectory = false;
        private Pen savedTrajectoryPen = new Pen(Color.Blue, 3);

        // Spawn Target
        private Random random = new Random();

        // Target shotted
        private bool isExploding = false;
        private int explosionFrameCount = 0;

        // Charts
        private List<double> timePoints = new List<double>();
        private List<double> xPoints = new List<double>();
        private List<double> yPoints = new List<double>();
        private List<double> vxPoints = new List<double>();
        private List<double> vyPoints = new List<double>();

        public Form1()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            try {
                this.BulletPictureBox.Image = Image.FromFile(@"C:\Users\Juan\.gemini\antigravity\brain\c4de4c99-be45-4e43-a5ae-a98cb0702b70\projectile_fireball_1775414910311.png");
                this.Tree1PictureBox.Image = Image.FromFile(@"C:\Users\Juan\.gemini\antigravity\brain\c4de4c99-be45-4e43-a5ae-a98cb0702b70\asteroid_obstacle_1775415687518.png");
                this.Tree2PictureBox.Image = Image.FromFile(@"C:\Users\Juan\.gemini\antigravity\brain\c4de4c99-be45-4e43-a5ae-a98cb0702b70\asteroid_obstacle_1775415687518.png");
                this.TargetPictureBox.Image = Image.FromFile(@"C:\Users\Juan\.gemini\antigravity\brain\c4de4c99-be45-4e43-a5ae-a98cb0702b70\enemy_robot_1775415005833.png"); // Cambiaremos este si sale el UFO
                this.Slingshot1PictureBox.Image = Image.FromFile(@"C:\Users\Juan\.gemini\antigravity\brain\c4de4c99-be45-4e43-a5ae-a98cb0702b70\cannon_slingshot_1775415063068.png");
                this.Slingshot2PictureBox.Image = Image.FromFile(@"C:\Users\Juan\.gemini\antigravity\brain\c4de4c99-be45-4e43-a5ae-a98cb0702b70\cannon_slingshot_1775415063068.png");
                
                this.BackgroundImageLayout = ImageLayout.Stretch;
                
                this.BulletPictureBox.SizeMode = PictureBoxSizeMode.Zoom;
                this.Tree1PictureBox.SizeMode = PictureBoxSizeMode.Zoom;
                this.Tree2PictureBox.SizeMode = PictureBoxSizeMode.Zoom;
                this.TargetPictureBox.SizeMode = PictureBoxSizeMode.Zoom;
                this.Slingshot1PictureBox.SizeMode = PictureBoxSizeMode.Zoom;
                this.Slingshot2PictureBox.SizeMode = PictureBoxSizeMode.Zoom;

                // Transparencias para los obstáculos
                this.Tree1PictureBox.BackColor = Color.Transparent;
                this.Tree2PictureBox.BackColor = Color.Transparent;
                this.TargetPictureBox.BackColor = Color.Transparent;
                this.BulletPictureBox.BackColor = Color.Transparent;
                this.Slingshot1PictureBox.BackColor = Color.Transparent;
                this.Slingshot2PictureBox.BackColor = Color.Transparent;

                // Ocultar labels obsoletos del Designer para integrarlos al HUD puro
                this.ScoreLabel.Visible = false;
                this.DeltaXYLabel.Visible = false;
            } catch {}
        }
        

        private void Form1_Move(object sender, EventArgs e)
        {
            if (backForm != null)
            {
                backForm.Location = this.Location;
            }
        }
        private void DataButton_Click(object sender, EventArgs e)
        {
            if (InfoTabControl.Visible) { 
                InfoTabControl.Visible = false;
                DataButton.BackColor = Color.FromArgb(60, 40, 100);
                DataButton.ForeColor = Color.White;
            }
            else { 
                InfoTabControl.Visible = true;
                DataButton.BackColor = Color.FromArgb(80, 200, 120);
                DataButton.ForeColor = Color.Black;
            }
        }
        private void LaunchManuallyButton_Click(object sender, EventArgs e)
        {
            if (stopped || isExploding || timer1.Enabled) { 
                MessageBox.Show("Presione reinciar para ejecutar otro lanzamiento",
                               "Lanzamiento en espera",
                               MessageBoxButtons.OK,
                               MessageBoxIcon.Information);
                return;
            }
            if (IsValidDeltaValue(LaunchManualDXTextBox.Text) && IsValidDeltaValue(LaunchManualDYTextBox.Text))
            {
                int dx = int.Parse(LaunchManualDXTextBox.Text);
                int dy = int.Parse(LaunchManualDYTextBox.Text);

                LaunchWithManualValues(dx, dy);
            }
            else
            {
                MessageBox.Show("Por favor ingrese valores numéricos entre 1 y 110 en ambos campos.",
                               "Valores Inválidos",
                               MessageBoxButtons.OK,
                               MessageBoxIcon.Warning);

                if (!IsValidDeltaValue(LaunchManualDXTextBox.Text))
                    LaunchManualDXTextBox.Focus();
                else
                    LaunchManualDYTextBox.Focus();
            }
        }
        private bool IsValidDeltaValue(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return false;

            if (!int.TryParse(text, out int value))
                return false;

            return value >= 1 && value <= 110;
        }
        private void LaunchWithManualValues(int dx, int dy)
        {

            BulletPictureBox.Visible = true;
            BulletPictureBox.Location = backForm.BulletLocation;
            initialBulletX = backForm.BulletLocation.X;
            initialBulletY = backForm.BulletLocation.Y;

            deltaX = dx;
            deltaY = dy;
            trajectoryX0 = deltaX * -1;
            trajectoryY0 = deltaY * -1;
            velocityX = deltaX;
            velocityY = deltaY;
            t = 0;

            bounceCount = 0;
            bouncingLeft = false;
            targetHit = false;
            maxHeight = 0;
            totalTime = 0;
            bounceTimes.Clear();
            trajectoryPoints.Clear();
            currentBounceData.Clear();
            ClearDataLists();
            ResetLaunchVariables();

            DeltaXYLabel.Text = $"ΔX: {deltaX} px, ΔY: {deltaY} px";

            timer1.Start();

            Console.WriteLine($"🎯 LANZAMIENTO MANUAL: DeltaX={dx}, DeltaY={dy}");
        }

        // Starfield variables
        private Random starRand = new Random();
        private List<PointF> stars = new List<PointF>();
        private List<float> starSpeeds = new List<float>();
        
        // Función para inicializar estrellas
        private void InitStars()
        {
            int numStars = 100;
            for (int i=0; i<numStars; i++) {
                stars.Add(new PointF(starRand.Next(2000), starRand.Next(1500)));
                starSpeeds.Add((float)(starRand.NextDouble() * 1.5 + 0.2));
            }
        }
        
        private void ProcessControlRecursive(Control.ControlCollection controls)
        {
            foreach (Control c in controls)
            {
                if (c is Button && c.Text.Contains("Charlie")) {
                    c.Text = "Atacar Nave";
                    c.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                    c.BackColor = Color.MediumPurple;
                    c.ForeColor = Color.White;
                }
                if (c.Name.Contains("ScoreLabel") || c.Name.Contains("DeltaXYLabel") || c.Name.Contains("TabControl")) {
                    c.Visible = false;
                    continue;
                }
                // Botones elegantes
                if (c is Button btn) {
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderSize = 1;
                    btn.BackColor = Color.MediumPurple;
                    btn.ForeColor = Color.White;
                    btn.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                }
                if (c is TextBox tb) {
                    tb.BackColor = Color.FromArgb(20, 15, 40);
                    tb.ForeColor = Color.White;
                    tb.BorderStyle = BorderStyle.FixedSingle;
                }
                
                if (c is Panel || c is GroupBox || c.Name.ToLower().Contains("panel")) {
                    if (c.Name != "AreaSpawnPanel") {
                        c.BackColor = Color.FromArgb(10, 5, 20); // Integrarlo completamente al fondo espacial
                        c.ForeColor = Color.White;
                    }
                }
                
                if (c is Label) {
                    c.ForeColor = Color.White;
                    c.BackColor = Color.Transparent;
                }
                
                if (c.HasChildren) {
                    ProcessControlRecursive(c.Controls);
                }
            }
        }

        private void MakeTransparent(PictureBox pb)
        {
            if (pb.Image != null) {
                Bitmap bmp = new Bitmap(pb.Image);
                Color refColor = bmp.GetPixel(2, 2);
                for (int x = 0; x < bmp.Width; x++) {
                    for (int y = 0; y < bmp.Height; y++) {
                        Color c = bmp.GetPixel(x, y);
                        int dist = (c.R - refColor.R)*(c.R - refColor.R) + 
                                   (c.G - refColor.G)*(c.G - refColor.G) + 
                                   (c.B - refColor.B)*(c.B - refColor.B);
                        if (dist < 1200) { 
                            bmp.SetPixel(x, y, Color.Transparent);
                        }
                    }
                }
                pb.Image = bmp;
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.Text = "Simulador Movimiento Parabólico - Defensa Espacial";
            this.BackColor = Color.FromArgb(8, 4, 18);
            this.BackgroundImage = null;
            this.GroundPictureBox.BackColor = Color.FromArgb(20, 20, 50);

            // La bala se dibuja procedimentalmente en OnPaint — limpiar imagen
            BulletPictureBox.Image = null;
            
            // Procesar todos los controles para estilo espacial
            ProcessControlRecursive(this.Controls);
            
            // Transparencias pixel-perfect para los sprites
            MakeTransparent(this.Tree1PictureBox);
            MakeTransparent(this.Tree2PictureBox);
            MakeTransparent(this.TargetPictureBox);
            MakeTransparent(this.Slingshot1PictureBox);
            MakeTransparent(this.Slingshot2PictureBox);
            if (this.ExplosionPictureBox != null) MakeTransparent(this.ExplosionPictureBox);
            if (this.TargetHitPictureBox != null) MakeTransparent(this.TargetHitPictureBox);

            // === FIX VISUAL: panel3 es el recuadro gris top-left — ocultarlo completamente ===
            this.panel3.Visible = false;

            // Aumentar tamaño de nave enemiga y explosión
            if (this.TargetPictureBox != null) this.TargetPictureBox.Size = new System.Drawing.Size(120, 120);
            if (this.ExplosionPictureBox != null) this.ExplosionPictureBox.Size = new System.Drawing.Size(160, 160);
            if (this.BulletPictureBox != null) this.BulletPictureBox.Size = new System.Drawing.Size(40, 40); 

            // --- REDISEÑO DE NIVEL PROFESIONAL ---
            // Asteroide 1 (Pequeño): Barrera baja táctica
            Tree1PictureBox.Size = new Size(80, 80);
            Tree1PictureBox.Location = new Point(320, this.ClientSize.Height - 140);

            // Asteroide 2 (Grande): Obstáculo masivo central
            Tree2PictureBox.Size = new Size(160, 160);
            Tree2PictureBox.Location = new Point(520, this.ClientSize.Height - 380);

            // Asegurarnos que el suelo cubra todo el fondo
            GroundPictureBox.Width = this.ClientSize.Width;
            GroundPictureBox.Height = 60;
            GroundPictureBox.Location = new Point(0, this.ClientSize.Height - 60);

            // === FIX VISUAL: panel2 = barra de botones superior — hacerla espacial ===
            this.panel2.BackColor = Color.FromArgb(12, 8, 30);
            this.panel2.Size = new System.Drawing.Size(650, 34);
            this.panel2.Location = new System.Drawing.Point(this.ClientSize.Width - 650, 0);

            // === FIX VISUAL: panel1 = sub-panel con ΔX/ΔY — hacerlo transparente/espacial ===
            this.panel1.BackColor = Color.FromArgb(12, 8, 30);
            this.label1.ForeColor = Color.Cyan;
            this.label2.ForeColor = Color.Cyan;
            this.label1.BackColor = Color.Transparent;
            this.label2.BackColor = Color.Transparent;

            // === FIX BOTONES: ampliar tamaño para que el texto no se corte ===
            this.DataButton.Size = new System.Drawing.Size(95, 26);
            this.DataButton.Text = "📊 Datos";
            this.DataButton.Font = new Font("Segoe UI", 8, FontStyle.Bold);
            this.DataButton.ForeColor = Color.White;
            this.DataButton.BackColor = Color.FromArgb(60, 40, 120);
            this.DataButton.FlatStyle = FlatStyle.Flat;
            this.DataButton.FlatAppearance.BorderColor = Color.MediumPurple;
            this.DataButton.FlatAppearance.BorderSize = 1;

            this.RestartButton.Size = new System.Drawing.Size(105, 26);
            this.RestartButton.Text = "🔄 Reiniciar";
            this.RestartButton.Font = new Font("Segoe UI", 8, FontStyle.Bold);
            this.RestartButton.ForeColor = Color.White;
            this.RestartButton.BackColor = Color.FromArgb(180, 50, 50);
            this.RestartButton.FlatStyle = FlatStyle.Flat;
            this.RestartButton.FlatAppearance.BorderColor = Color.OrangeRed;
            this.RestartButton.FlatAppearance.BorderSize = 1;

            this.HitTargetButton.Size = new System.Drawing.Size(120, 26);
            this.HitTargetButton.Text = "🎯 Atacar Nave";
            this.HitTargetButton.Font = new Font("Segoe UI", 8, FontStyle.Bold);
            this.HitTargetButton.ForeColor = Color.White;
            this.HitTargetButton.BackColor = Color.FromArgb(150, 80, 0);
            this.HitTargetButton.FlatStyle = FlatStyle.Flat;
            this.HitTargetButton.FlatAppearance.BorderColor = Color.Orange;
            this.HitTargetButton.FlatAppearance.BorderSize = 1;

            this.LaunchManuallyButton.Size = new System.Drawing.Size(95, 26);
            this.LaunchManuallyButton.Text = "🚀 Lanzar";
            this.LaunchManuallyButton.Font = new Font("Segoe UI", 8, FontStyle.Bold);
            this.LaunchManuallyButton.ForeColor = Color.White;
            this.LaunchManuallyButton.BackColor = Color.FromArgb(20, 100, 180);
            this.LaunchManuallyButton.FlatStyle = FlatStyle.Flat;
            this.LaunchManuallyButton.FlatAppearance.BorderColor = Color.DeepSkyBlue;
            this.LaunchManuallyButton.FlatAppearance.BorderSize = 1;

            // Anchar panel2 para que la derecha no corte Botones (ocupa todo el ancho de la página derecha a izquierda)
            this.panel2.Size = new System.Drawing.Size(650, 34);
            this.panel2.Location = new System.Drawing.Point(this.ClientSize.Width - 650, 0);

            // Ajustar posición de botones en panel2 para que no se superpongan (y que el RestartButton no quede truncado al final)
            this.panel1.Location = new System.Drawing.Point(3, 3);            // ΔX/ΔY inputs: izquierda
            this.LaunchManuallyButton.Location = new System.Drawing.Point(155, 3); // Dentro de panel1
            
            // Estos caen fuera de panel1, en panel2
            this.panel1.Size = new System.Drawing.Size(260, 30);
            this.HitTargetButton.Location = new System.Drawing.Point(270, 4);  // Atacar nave
            this.DataButton.Location = new System.Drawing.Point(400, 4);       // Datos
            this.RestartButton.Location = new System.Drawing.Point(505, 4);    // Reiniciar

            InitStars();

            backForm = new Form2()
            {
                StartPosition = FormStartPosition.Manual,
                Size = this.Size,
                Location = this.Location,
                ShowInTaskbar = false
            };
            backForm.Show();
            this.BringToFront();
            AreaSpawnPanel.Location = backForm.AreaSpawnLocation;
            BulletPictureBox.Location = backForm.BulletLocation;
            Slingshot1PictureBox.Location = backForm.Slingshot1Location;
            Slingshot2PictureBox.Location = backForm.Slingshot2Location;
            GroundPictureBox.Location = backForm.GroundLocation;
            Tree1PictureBox.Location = backForm.Tree1Location;
            Tree2PictureBox.Location = backForm.Tree2Location;
            GridPictureBox.Location = backForm.GridLocation;
            AreaSpawnPanel.Size = backForm.AreaSpawnSize;
            BulletPictureBox.Size = backForm.BulletSize;
            Slingshot1PictureBox.Size = backForm.Slingshot1Size;
            Slingshot2PictureBox.Size = backForm.Slingshot2Size;
            GroundPictureBox.Size = backForm.GroundSize;
            Tree1PictureBox.Size = backForm.Tree1Size;
            Tree2PictureBox.Size = backForm.Tree2Size;
            GridPictureBox.Size = backForm.GridSize;
            initialBulletX = BulletPictureBox.Location.X;
            initialBulletY = BulletPictureBox.Location.Y;
            timer1.Interval = 1;
            SpawnTargetRandomly();
            
            this.ScoreLabel.Visible = false;
            this.DeltaXYLabel.Visible = false;
            
            InfoTabControl.Visible = false;
        }
        [System.Runtime.InteropServices.DllImport("Gdi32.dll", EntryPoint = "CreateRoundRectRgn")]
        private static extern IntPtr CreateRoundRectRgn(int nLeftRect, int nTopRect, int nRightRect, int nBottomRect, int nWidthEllipse, int nHeightEllipse);

        private void SpawnTargetRandomly()
        {
            if (TargetPictureBox != null && AreaSpawnPanel != null)
            {
                int maxX = AreaSpawnPanel.Width - TargetPictureBox.Width;
                int maxY = AreaSpawnPanel.Height - TargetPictureBox.Height;

                if (maxX > 0 && maxY > 0)
                {
                    int randomX = random.Next(0, maxX);
                    int randomY = random.Next(0, maxY);

                    TargetPictureBox.Location = new Point(
                        AreaSpawnPanel.Location.X + randomX,
                        AreaSpawnPanel.Location.Y + randomY
                    );
                }
            }
        }
        private void RubyPictureBox_MouseDown(object sender, MouseEventArgs e)
        {
            if (stopped) return;
            if (e.Button == MouseButtons.Left && !isDragging)
            {
                startMouseX = e.X;
                startMouseY = e.Y;
                isDragging = true;
            }
        }
        private void RubyPictureBox_MouseMove(object sender, MouseEventArgs e)
        {
            if (stopped) return;
            if (e.Button == MouseButtons.Left)
            {
                Point formPoint = this.PointToClient(Control.MousePosition);

                if (formPoint.Y > (initialBulletY + startMouseY) && formPoint.X < (initialBulletX + startMouseX))
                {
                    newY = formPoint.Y - startMouseY;
                    newX = formPoint.X - startMouseX;
                    deltaX = initialBulletX - newX;
                    deltaY = newY - initialBulletY;
                    if (deltaX <= 110 && deltaY <= 110)
                    {
                        BulletPictureBox.Location = new Point(newX, newY);
                    }
                    DeltaXYLabel.Text = $"ΔX: {deltaX} px, ΔY: {deltaY} px";

                }

            }
        }
        private void RubyPictureBox_MouseUp(object sender, MouseEventArgs e)
        {
            if (stopped) return;
            if (e.Button == MouseButtons.Left)
            {
                Slingshot1PictureBox.Visible = false;
                Slingshot2PictureBox.Visible = true;
                if (deltaX > 110) deltaX = 110;
                if (deltaY > 110) deltaY = 110;
                trajectoryX0 = deltaX * -1;
                trajectoryY0 = deltaY * -1;
                velocityX = deltaX;
                velocityY = deltaY;
                t = 0;
                DeltaXYLabel.Text = $"ΔX: {deltaX} px, ΔY: {deltaY} px";

                bounceCount = 0;
                coefficientOfRestitution = 0.7;

                bouncingLeft = false;
                maxHeight = 0;
                maxVelocity = 0;
                totalTime = 0;
                bounceTimes.Clear();
                trajectoryPoints.Clear();
                currentBounceData.Clear();
                targetHit = false;
                ClearDataLists();
                ResetLaunchVariables();
                showingSavedTrajectory = false;
                timer1.Start();
            }
            isDragging = false;
        }
        private void timer1_Tick(object sender, EventArgs e)
        {
            if (t > 2 && bounceCount == 0)
            {
                Slingshot1PictureBox.Visible = true;
                Slingshot2PictureBox.Visible = false;
            }
            
            double xt = velocityX * t + trajectoryX0;
            double yt = (-0.5 * gravity * t * t) + (velocityY * t) + trajectoryY0;

            double currentTime = totalTime + t;
            Point newPosition = new Point(initialBulletX + (int)xt, initialBulletY - (int)yt);

            timePoints.Add(currentTime * 2 / 10);
            xPoints.Add(newPosition.X);
            yPoints.Add(this.Height - newPosition.Y);

            double currentVX = velocityX; 
            double currentVY = velocityY - gravity * t;

            vxPoints.Add(currentVX);
            vyPoints.Add(currentVY);

            BulletPictureBox.Location = newPosition;

            Point centerPoint = new Point(
                newPosition.X + BulletPictureBox.Width / 2,
                newPosition.Y + BulletPictureBox.Height / 2
            );
            trajectoryPoints.Add(centerPoint);

            CalculateFlightData();
            this.Invalidate();

            // --- Condición de salida por borde o demasiados rebotes ---
            if (
                BulletPictureBox.Location.X < -BulletPictureBox.Width ||
                BulletPictureBox.Location.Y > this.ClientSize.Height ||
                bounceCount > 6)
            {
                timer1.Stop();
                CalculateFlightData();
                SaveFlightData();
                bouncingLeft = false;
                stopped = true;
                this.Invalidate();
                return;
            }

            // --- Colisión con el TARGET (nave enemiga) con hitbox refinado ---
            Rectangle targetHitbox = GetSafeBounds(TargetPictureBox.Bounds, 25); // Reducir 25px por lado
            Rectangle bulletHitbox = GetSafeBounds(BulletPictureBox.Bounds, 5);  // Reducir 5px por lado

            if (bulletHitbox.IntersectsWith(targetHitbox) && !targetHit)
            {
                targetHit = true;
                bounceTimes.Add(currentTime);
                // Registrar datos de rebote en target
                double vMagHit = Math.Sqrt(currentVX * currentVX + currentVY * currentVY);
                currentBounceData.Add($"[TARGET] T={currentTime:F2}s, |V|={vMagHit:F2}px/s");
                // Rebote en target: reduce velocidad 40% y rebota hacia arriba
                velocityX = velocityX * coefficientOfRestitution * (bouncingLeft ? -1 : 1);
                velocityY = Math.Abs(currentVY) * coefficientOfRestitution;
                trajectoryX0 = 0;
                trajectoryY0 = 0;
                initialBulletX = BulletPictureBox.Location.X;
                initialBulletY = BulletPictureBox.Location.Y;
                totalTime += t;
                t = 0;
                bounceCount++;
                score++; // INCREMENTAR NAVES DESTRUIDAS
                
                // Animación de impacto
                if (ExplosionPictureBox != null) StartExplosion();
                return;
            }

            // --- Colisión con obstáculos/suelo ---
            if (CheckCollision(BulletPictureBox.Bounds))
            {
                // La rúbrica pide: rebote en objetivo + 1 rebote más (total 2)
                if (targetHit && bounceCount >= 2)
                {
                    timer1.Stop();

                    CalculateFlightData();
                    SaveFlightData();
                    bouncingLeft = false;
                    stopped = true;
                    this.Invalidate();
                    return;
                }
                bounceTimes.Add(currentTime);
                trajectoryX0 = 0;
                trajectoryY0 = 0;
                double impactVX = velocityX;
                double impactVY = velocityY - gravity * t;
                HandleBounce(BulletPictureBox.Bounds, ref initialBulletX, ref initialBulletY, ref impactVX, ref impactVY, false);
                velocityX = impactVX;
                velocityY = impactVY;
            }

            t += 0.1;
        }
        private bool CheckCollision(Rectangle bullet)
        {
            Point bulletCenter = new Point(bullet.X + bullet.Width / 2, bullet.Y + bullet.Height / 2);
            int bulletRadius = bullet.Width / 2 - 2; // Pequeño margen interno

            // Colisión circular perfecta: Distancia < (Radio1 + Radio2)
            // Asteroide 1 (80x80 -> Radio ~30)
            if (IsDistanceCollision(bulletCenter, GetCenter(Tree1PictureBox), bulletRadius + 30)) return true;

            // Asteroide 2 (160x160 -> Radio ~65)
            if (IsDistanceCollision(bulletCenter, GetCenter(Tree2PictureBox), bulletRadius + 65)) return true;

            // Suelo y Grid siguen siendo rectangulares
            Rectangle b = GetSafeBounds(bullet, 2);
            return b.IntersectsWith(GetSafeBounds(GroundPictureBox.Bounds, 0)) ||
                   b.IntersectsWith(GetSafeBounds(GridPictureBox.Bounds, 0));
        }

        private bool IsDistanceCollision(Point p1, Point p2, int combinedRadii)
        {
            double dist = Math.Sqrt(Math.Pow(p1.X - p2.X, 2) + Math.Pow(p1.Y - p2.Y, 2));
            return dist <= combinedRadii;
        }

        private Point GetCenter(PictureBox pb)
        {
            return new Point(pb.Location.X + pb.Width / 2, pb.Location.Y + pb.Height / 2);
        }


        // Método para reducir las cajas de colisión y que coincidan con la imagen visual
        private Rectangle GetSafeBounds(Rectangle rect, int padding)
        {
            Rectangle safe = rect;
            safe.Inflate(-padding, -padding);
            return safe;
        }
        private void HandleBounce(Rectangle bullet, ref int initialBulletX, ref int initialBulletY, ref double velocityX, ref double velocityY, bool isSimulating = false)
        {
            if(!isSimulating) bounceCount++;

            string collisionSide = DetectCollisionSide(bullet);
            switch (collisionSide)
            {
                case "left":
                    initialBulletX = bullet.X - 4;
                    initialBulletY = bullet.Y;
                    velocityX = Math.Abs(velocityX) * -coefficientOfRestitution;
                    velocityY = velocityY;
                    bouncingLeft = true;
                    break;
                case "right":
                    initialBulletX = bullet.X + 4;
                    initialBulletY = bullet.Y;
                    velocityX = Math.Abs(velocityX) * coefficientOfRestitution;
                    velocityY = velocityY;
                    bouncingLeft = false;
                    break;
                case "top":
                    initialBulletX = bullet.X;
                    initialBulletY = bullet.Y - 4;
                    velocityX = velocityX * coefficientOfRestitution;
                    velocityY = Math.Abs(velocityY) * coefficientOfRestitution;
                    break;
                case "bottom":
                    initialBulletX = bullet.X;
                    initialBulletY = bullet.Y + 4;
                    velocityX = velocityX * coefficientOfRestitution;
                    velocityY = Math.Abs(velocityY) * -coefficientOfRestitution;
                    break;
            }

            // Registrar los datos del rebote
            if(!isSimulating) {
                double currentVelocityMag = Math.Sqrt(velocityX * velocityX + velocityY * velocityY);
                currentBounceData.Add($"T={(totalTime + t):F2}s, Pos={bullet.Location}, V={currentVelocityMag:F2}px/s");
                totalTime += t;
                t = 0;
            }
            
            trajectoryX0 = 0;
            trajectoryY0 = 0;

        }
        private string DetectCollisionSide(Rectangle bullet)
        {
            Point bulletCenter = new Point(bullet.X + bullet.Width / 2, bullet.Y + bullet.Height / 2);
            int bulletRadius = bullet.Width / 2;

            if (IsDistanceCollision(bulletCenter, GetCenter(Tree1PictureBox), bulletRadius + 30))
                return GetCollisionSide(bullet, GetSafeBounds(Tree1PictureBox.Bounds, 10));
            if (IsDistanceCollision(bulletCenter, GetCenter(Tree2PictureBox), bulletRadius + 65))
                return GetCollisionSide(bullet, GetSafeBounds(Tree2PictureBox.Bounds, 15));
            
            Rectangle b = GetSafeBounds(bullet, 2);
            if (b.IntersectsWith(GetSafeBounds(GroundPictureBox.Bounds, 0)))
                return GetCollisionSide(b, GetSafeBounds(GroundPictureBox.Bounds, 0));
            if (b.IntersectsWith(GetSafeBounds(GridPictureBox.Bounds, 0)))
                return GetCollisionSide(b, GetSafeBounds(GridPictureBox.Bounds, 10));
            if (b.IntersectsWith(GetSafeBounds(TargetPictureBox.Bounds, 25)))
                return GetCollisionSide(b, GetSafeBounds(TargetPictureBox.Bounds, 25));

            return "screen_edge";
        }
        private string GetCollisionSide(Rectangle bulletBounds, Rectangle obstacleBounds)
        {

            int overlapLeft = bulletBounds.Right - obstacleBounds.Left;
            int overlapRight = obstacleBounds.Right - bulletBounds.Left;
            int overlapTop = bulletBounds.Bottom - obstacleBounds.Top;
            int overlapBottom = obstacleBounds.Bottom - bulletBounds.Top;

            int minOverlap = Math.Min(Math.Min(overlapLeft, overlapRight), Math.Min(overlapTop, overlapBottom));

            if (minOverlap == overlapLeft) return "left";
            if (minOverlap == overlapRight) return "right";
            if (minOverlap == overlapTop) return "top";
            if (minOverlap == overlapBottom) return "bottom";

            return "unknown";
        }
        private void CalculateFlightData()
        {
            double currentX = BulletPictureBox.Location.X;
            double currentY = BulletPictureBox.Location.Y;

            if (currentX > maxX) maxX = currentX;
            if (currentY > maxY) maxY = currentY;

            double currentHeight = initialBulletY - BulletPictureBox.Location.Y;
            double currentVX = velocityX; 
            double currentVY = velocityY - gravity * t;

            if (currentHeight > maxHeight)
            {
                maxHeight = currentHeight;
                vXMaxHeight = currentVX;
                vYMaxHeight = currentVY;
            }

            double currentTotalVelocity = Math.Sqrt(currentVX * currentVX + currentVY * currentVY);

            if (currentTotalVelocity > maxVelocity)
            {
                maxVelocity = currentTotalVelocity;
            }

            finalVelocityX = currentVX;
            finalVelocityY = currentVY;
        }
        private void CalculateAllLaunchData(LaunchData launch)
        {
            totalTime = timePoints.Count > 0 ? timePoints[timePoints.Count - 1] : 0;

            if (vxPoints.Count > 0 && vyPoints.Count > 0)
            {
                launch.VIX = vxPoints[0];
                launch.VIY = vyPoints[0];
                launch.VIMagnitude = Math.Sqrt(launch.VIX * launch.VIX + launch.VIY * launch.VIY);
                launch.VIAngle = Math.Atan2(launch.VIY, launch.VIX) * (180 / Math.PI);
            }

            if (vxPoints.Count > 0 && vyPoints.Count > 0)
            {
                launch.VFX = vxPoints[vxPoints.Count - 1];
                launch.VFY = vyPoints[vyPoints.Count - 1];
                launch.VFMagnitude = Math.Sqrt(launch.VFX * launch.VFX + launch.VFY * launch.VFY);
                launch.VFAngle = Math.Atan2(launch.VFY, launch.VFX) * (180 / Math.PI);
            }

            launch.MaxVelocity = FindVelocityAtMaxHeight();

            launch.VelocityAngleAtMaxHeight = FindAngleAtMaxHeight();

            launch.MaxX = (xPoints.Count > 0) ? xPoints.Max() : 0;
            launch.MaxY = (yPoints.Count > 0) ? yPoints.Max() : 0;
            launch.MaxHeight = maxHeight;

            launch.LaunchAngle = Math.Atan2(deltaY, deltaX) * (180 / Math.PI);
        }
        private double FindVelocityAtMaxHeight()
        {
            if (vyPoints.Count == 0) return 0;

            double minVy = double.MaxValue;
            int maxHeightIndex = 0;

            for (int i = 0; i < vyPoints.Count; i++)
            {
                if (Math.Abs(vyPoints[i]) < Math.Abs(minVy))
                {
                    minVy = vyPoints[i];
                    maxHeightIndex = i;
                }
            }

            if (maxHeightIndex < vxPoints.Count)
            {
                double vxAtMaxHeight = vxPoints[maxHeightIndex];
                double vyAtMaxHeight = vyPoints[maxHeightIndex];
                return Math.Sqrt(vxAtMaxHeight * vxAtMaxHeight + vyAtMaxHeight * vyAtMaxHeight);
            }

            return 0;
        }
        private double FindAngleAtMaxHeight()
        {
            if (vyPoints.Count == 0) return 0;

            double minVy = double.MaxValue;
            int maxHeightIndex = 0;

            for (int i = 0; i < vyPoints.Count; i++)
            {
                if (Math.Abs(vyPoints[i]) < Math.Abs(minVy))
                {
                    minVy = vyPoints[i];
                    maxHeightIndex = i;
                }
            }

            if (maxHeightIndex < vxPoints.Count && maxHeightIndex < vyPoints.Count)
            {
                double vx = vxPoints[maxHeightIndex];
                double vy = vyPoints[maxHeightIndex];
                return Math.Atan2(vy, vx) * (180 / Math.PI);
            }

            return 0;
        }
        private void SaveFlightData()
        {
            LaunchData currentLaunch = new LaunchData
            {
                LaunchNumber = currentLaunchNumber,
                TotalTime = totalTime + t,
                MaxHeight = maxHeight,
                MaxVelocity = maxVelocity,
                DeltaX = deltaX,
                DeltaY = deltaY,
                MaxX = maxX,
                MaxY = maxY,
                TimePoints = new List<double>(timePoints),
                VelocityXPoints = new List<double>(vxPoints),
                VelocityYPoints = new List<double>(vyPoints),
                TrajectoryPoints = new List<Point>(trajectoryPoints),
                BounceData = new List<string>(currentBounceData)
            };

            CalculateAllLaunchData(currentLaunch);
            savedLaunches.Add(currentLaunch);

            InfoDataGridView.Rows.Add(
                currentLaunchNumber.ToString(),
                $"{currentLaunch.TotalTime:F2} s",
                $"{currentLaunch.MaxX:F2} px",
                $"{currentLaunch.MaxY:F2} px",
                $"{currentLaunch.MaxVelocity:F2} px/s",
                $"{currentLaunch.VelocityAngleAtMaxHeight:F1}°",
                $"{currentLaunch.VIX:F2} px/s",
                $"{currentLaunch.VIY:F2} px/s",
                $"{currentLaunch.VIMagnitude:F2} px/s",
                $"{currentLaunch.VIAngle:F1}°",
                $"{currentLaunch.VFX:F2} px/s",
                $"{currentLaunch.VFY:F2} px/s",
                $"{currentLaunch.VFMagnitude:F2} px/s",
                $"{currentLaunch.VFAngle:F1}°"
            );

            currentLaunchNumber++;
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // Dibujar las estrellas futuristas en el fondo
            if (stars.Count > 0)
            {
                foreach (var star in stars)
                {
                    e.Graphics.FillEllipse(Brushes.LightCyan, star.X, star.Y, 2, 2);
                }
            }

            if (!showingSavedTrajectory && trajectoryPoints.Count > 1)
            {
                for (int i = 0; i < trajectoryPoints.Count - 1; i++)
                {
                    int alpha = 255 - (int)((i / (float)trajectoryPoints.Count) * 200);
                    trajectoryPen.Color = Color.FromArgb(alpha, Color.Yellow);
                    e.Graphics.DrawLine(trajectoryPen, trajectoryPoints[i], trajectoryPoints[i + 1]);
                }
            }

            if (showingSavedTrajectory && displayedTrajectory.Count > 1)
            {
                for (int i = 0; i < displayedTrajectory.Count - 1; i++)
                {
                    int alpha = 200 - (int)((i / (float)displayedTrajectory.Count) * 150);
                    savedTrajectoryPen.Color = Color.FromArgb(alpha, Color.LawnGreen);
                    e.Graphics.DrawLine(savedTrajectoryPen, displayedTrajectory[i], displayedTrajectory[i + 1]);
                }
            } // <- cierre del if showingSavedTrajectory

            // Dibujar proyectil energético - CIRCULAR PERFECTO sin importar BulletPictureBox
            if (BulletPictureBox.Visible) {
                // Hacer un cuadrado perfecto basado en el ancho
                int size = 16;
                int centerX = BulletPictureBox.Bounds.X + (BulletPictureBox.Width / 2);
                int centerY = BulletPictureBox.Bounds.Y + (BulletPictureBox.Height / 2);
                
                Rectangle perfectCircleBounds = new Rectangle(centerX - size/2, centerY - size/2, size, size);

                // Dibuja el centro brillante
                e.Graphics.FillEllipse(Brushes.White, perfectCircleBounds);
                
                // Dibuja el aura cyan
                e.Graphics.DrawEllipse(Pens.Cyan, perfectCircleBounds.X - 2, perfectCircleBounds.Y - 2, perfectCircleBounds.Width + 4, perfectCircleBounds.Height + 4);
                
                // Dibuja el contorno exterior de dispersión
                Pen externalAura = new Pen(Color.FromArgb(100, 0, 100, 255), 2);
                e.Graphics.DrawEllipse(externalAura, perfectCircleBounds.X - 5, perfectCircleBounds.Y - 5, perfectCircleBounds.Width + 10, perfectCircleBounds.Height + 10);
            }

            DrawHUD(e.Graphics); // Dibuja la información en tiempo real
        }

        private void DrawHUD(Graphics g)
        {
            // Calcular velocidades actuales
            double currentVX = velocityX;
            double currentVY = (timer1.Enabled) ? velocityY - gravity * t : finalVelocityY;
            double vMag = Math.Sqrt(currentVX * currentVX + currentVY * currentVY);
            double vAng = Math.Atan2(currentVY, currentVX) * (180.0 / Math.PI);
            
            // Vel. en altura máxima
            double vMagMaxH = Math.Sqrt(vXMaxHeight * vXMaxHeight + vYMaxHeight * vYMaxHeight);
            double vAngMaxH = Math.Atan2(vYMaxHeight, vXMaxHeight) * (180.0 / Math.PI);

            // Vel. inicial
            double viX = vxPoints.Count > 0 ? vxPoints[0] : 0;
            double viY = vyPoints.Count > 0 ? vyPoints[0] : 0;
            double viMag = Math.Sqrt(viX * viX + viY * viY);
            double viAng = Math.Atan2(viY, viX) * (180.0 / Math.PI);

            // Vel. final
            double vfX = vxPoints.Count > 0 ? vxPoints[vxPoints.Count - 1] : 0;
            double vfY = vyPoints.Count > 0 ? vyPoints[vyPoints.Count - 1] : 0;
            double vfMag = Math.Sqrt(vfX * vfX + vfY * vfY);
            double vfAng = Math.Atan2(vfY, vfX) * (180.0 / Math.PI);

            // Fondo del HUD
            Rectangle hudRect = new Rectangle(5, 5, 265, 420);
            using (SolidBrush bgBrush = new SolidBrush(Color.FromArgb(210, 8, 4, 25)))
                g.FillRectangle(bgBrush, hudRect);
            using (Pen borderPen = new Pen(Color.FromArgb(160, 130, 80, 220), 2))
                g.DrawRectangle(borderPen, hudRect);
            // Linea decorativa top
            using (Pen accentPen = new Pen(Color.FromArgb(200, 0, 200, 255), 1))
                g.DrawLine(accentPen, 8, 28, 267, 28);

            using (Font titleFont = new Font("Segoe UI", 10, FontStyle.Bold))
            using (Font dataFont  = new Font("Consolas", 8, FontStyle.Regular))
            using (Font sectionFont = new Font("Segoe UI", 8, FontStyle.Bold))
            {
                int x = 10; int Y = 8; int step = 15;

                void Title(string text, Color c) {
                    g.DrawString(text, titleFont, new SolidBrush(c), x, Y); Y += step + 4;
                }
                void Line(string text) {
                    g.DrawString(text, dataFont, Brushes.LightCyan, x + 8, Y); Y += step;
                }
                void Section(string text, Color c) {
                    g.DrawString(text, sectionFont, new SolidBrush(c), x, Y); Y += step + 1;
                }
                void Separator() {
                    using (Pen p = new Pen(Color.FromArgb(80, 130, 80, 200), 1))
                        g.DrawLine(p, x, Y, 265, Y);
                    Y += 4;
                }

                Title("DEFENSA ESPACIAL — DATOS HUD", Color.FromArgb(0, 210, 255));

                Section($"[*] Naves: {score}  |  Rebotes: {currentBounceData.Count}", Color.Magenta);
                Line($"ΔX: {deltaX}px   ΔY: {deltaY}px");
                Separator();

                Section("CINEMATICA GENERAL", Color.FromArgb(255, 210, 0));
                Line($"Tiempo vuelo : {(totalTime + t):F2} s");
                Line($"Alcance (Xmax): {maxX:F1} px");
                Line($"Altura maxima : {maxHeight:F1} px");
                Separator();

                Section("EN ALTURA MAXIMA", Color.Gold);
                Line($"Vx = {vXMaxHeight:F2} px/s");
                Line($"Vy = {vYMaxHeight:F2} px/s");
                Line($"|V| = {vMagMaxH:F2} px/s   θ = {vAngMaxH:F1}°");
                Separator();

                Section("VELOCIDAD INICIAL", Color.FromArgb(100, 255, 160));
                Line($"Vx = {viX:F2} px/s");
                Line($"Vy = {viY:F2} px/s");
                Line($"|V| = {viMag:F2} px/s   θ = {viAng:F1}°");
                Separator();

                Section("VELOCIDAD ACTUAL", Color.FromArgb(80, 180, 255));
                Line($"Vx = {currentVX:F2} px/s");
                Line($"Vy = {currentVY:F2} px/s");
                Line($"|V| = {vMag:F2} px/s   θ = {vAng:F1}°");
                Separator();

                if (!timer1.Enabled && vxPoints.Count > 0) {
                    Section("VELOCIDAD FINAL (impacto)", Color.Salmon);
                    Line($"Vx = {vfX:F2} px/s");
                    Line($"Vy = {vfY:F2} px/s");
                    Line($"|V| = {vfMag:F2} px/s   θ = {vfAng:F1}°");
                    Separator();
                }
            }
        }
        private void ShowSavedTrajectory(LaunchData launch)
        {
            displayedTrajectory = new List<Point>(launch.TrajectoryPoints);
            showingSavedTrajectory = true;
            DeltaXYLabel.Text = $"ΔX: {launch.DeltaX} px, ΔY: {launch.DeltaY} px";
            UpdateChartsWithLaunchData(launch);
            this.Invalidate();
        }
        private void StartExplosion()
        {
            if (isExploding) return;
            timer1.Stop(); 

            BulletPictureBox.Visible = false;
            TargetPictureBox.Visible = false;

            Point explosionCenter = new Point(
                TargetPictureBox.Location.X + TargetPictureBox.Width / 2 - ExplosionPictureBox.Width / 2,
                TargetPictureBox.Location.Y + TargetPictureBox.Height / 2 - ExplosionPictureBox.Height / 2
            );
            ExplosionPictureBox.Location = explosionCenter;

            ExplosionPictureBox.Visible = true;
            isExploding = true;
            explosionFrameCount = 0;

            // Nota: Ya no se muestra TargetHitPictureBox (Charlie)

            if (!timer2.Enabled)
            {
                timer2.Start();
            }

            ScoreLabel.Text = $"Puntuación: {++score}";
            SaveFlightData();
        }
        private void EndExplosion()
        {
            isExploding = false;
            explosionFrameCount = 0;
            ExplosionPictureBox.Visible = false;
            TargetPictureBox.Visible = true;
            TargetHitPictureBox.Visible = false;
            timer2.Stop();

            BulletPictureBox.Visible = true;
            BulletPictureBox.Location = backForm.BulletLocation;
            initialBulletX = BulletPictureBox.Location.X;
            initialBulletY = BulletPictureBox.Location.Y;

            SpawnTargetRandomly();

            trajectoryPoints.Clear();
            showingSavedTrajectory = false;
            this.Invalidate();
            stopped = false;
        }
        private void timer2_Tick(object sender, EventArgs e)
        {
            if (isExploding)
            {
                explosionFrameCount++;

                if (explosionFrameCount >= 30) EndExplosion();
            }
        }
        private void InfoTabControl_Selecting(object sender, TabControlCancelEventArgs e)
        {
            if (e.TabPage == tabPage2 || e.TabPage == tabPage3 || e.TabPage == tabPage4 || e.TabPage == tabPage5 || e.TabPage == tabPage6) // Cambia "ChartsTabPage" por el nombre real de tu pestaña
            {
                if (InfoDataGridView.SelectedRows.Count == 0 && !showingSavedTrajectory)
                {
                    MessageBox.Show("Por favor, seleccione primero un lanzamiento en la tabla de datos para ver las gráficas.",
                                  "Selección Requerida",
                                  MessageBoxButtons.OK,
                                  MessageBoxIcon.Information);
                    e.Cancel = true; 
                }
            }
        }
        private void InfoDataGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= savedLaunches.Count) return;

            LaunchData selectedLaunch = savedLaunches[e.RowIndex];

            ShowSavedTrajectory(selectedLaunch);
        }
        private void UpdateChartsWithLaunchData(LaunchData launch)
        {
            ClearAllCharts();

            if (launch.TimePoints == null || launch.TimePoints.Count == 0)
                return;

            List<double> velocityPoints = new List<double>();
            List<double> anglePoints = new List<double>(); 

            for (int i = 0; i < Math.Min(launch.VelocityXPoints.Count, launch.VelocityYPoints.Count); i++)
            {
                double velocity = Math.Sqrt(
                    launch.VelocityXPoints[i] * launch.VelocityXPoints[i] +
                    launch.VelocityYPoints[i] * launch.VelocityYPoints[i]
                );
                velocityPoints.Add(velocity);

                double angleRad = Math.Atan2(launch.VelocityYPoints[i], launch.VelocityXPoints[i]);
                double angleDeg = angleRad * (180 / Math.PI);
                anglePoints.Add(angleDeg);
            }

            int minCount = Math.Min(launch.TimePoints.Count, launch.TrajectoryPoints.Count);
            minCount = Math.Min(minCount, velocityPoints.Count);

            List<double> adjustedTimePoints = launch.TimePoints.Take(minCount).ToList();
            List<double> adjustedXPoints = launch.TrajectoryPoints.Take(minCount).Select(p => (double)p.X).ToList();
            List<double> adjustedYPoints = launch.TrajectoryPoints.Take(minCount).Select(p => (this.Height - (double)p.Y)).ToList();
            List<double> adjustedVX = launch.VelocityXPoints.Take(minCount).ToList();
            List<double> adjustedVY = launch.VelocityYPoints.Take(minCount).ToList();
            List<double> adjustedVelocity = velocityPoints.Take(minCount).ToList();
            List<double> adjustedAngle = anglePoints.Take(minCount).ToList();

            LaunchChart2Label.Text = $"Lanzamiento #{launch.LaunchNumber}";
            LaunchChart3Label.Text = $"Lanzamiento #{launch.LaunchNumber}";
            LaunchChart4Label.Text = $"Lanzamiento #{launch.LaunchNumber}";
            LaunchChart5Label.Text = $"Lanzamiento #{launch.LaunchNumber}";
            LaunchChart6Label.Text = $"Lanzamiento #{launch.LaunchNumber}";

            UpdateChart(XvsTChart, adjustedTimePoints, adjustedXPoints, "Tiempo (s)", "Posición X (px)", "X vs T");
            UpdateChart(YvsTChart, adjustedTimePoints, adjustedYPoints, "Tiempo (s)", "Posición Y (px)", "Y vs T");
            UpdateChart(XvsYChart, adjustedXPoints, adjustedYPoints, "Posición X (px)", "Posición Y (px)", "Trayectoria (X vs Y)");
            UpdateChart(VXvsTChart, adjustedTimePoints, adjustedVX, "Tiempo (s)", "Velocidad X (px/s)", "Vx vs T");
            UpdateChart(VYvsTChart, adjustedTimePoints, adjustedVY, "Tiempo (s)", "Velocidad Y (px/s)", "Vy vs T");
            UpdateChart(VvsTChart, adjustedTimePoints, adjustedVelocity, "Tiempo (s)", "Velocidad (px/s)", "Velocidad vs T");
            UpdateChart(AvsTChart, adjustedTimePoints, adjustedAngle, "Tiempo (s)", "Ángulo (°)", "θ vs T");

        }
        private void UpdateChart(System.Windows.Forms.DataVisualization.Charting.Chart chart, List<double> xValues, List<double> yValues, string xTitle, string yTitle, string seriesName)
        {
            if (chart == null || xValues == null || yValues == null || xValues.Count == 0 || yValues.Count == 0)
                return;

            chart.Series.Clear();
            chart.ChartAreas.Clear();

            var chartArea = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            chartArea.AxisX.Title = xTitle;
            chartArea.AxisY.Title = yTitle;
            chartArea.AxisX.MajorGrid.Enabled = true;
            chartArea.AxisY.MajorGrid.Enabled = true;

            chartArea.AxisX.IsStartedFromZero = false;
            chartArea.AxisY.IsStartedFromZero = false;

            chart.ChartAreas.Add(chartArea);

            var series = new System.Windows.Forms.DataVisualization.Charting.Series();
            series.Name = seriesName;
            series.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            series.Color = Color.Blue;
            series.BorderWidth = 2;

            int pointCount = Math.Min(xValues.Count, yValues.Count);
            for (int i = 0; i < pointCount; i++)
            {
                series.Points.AddXY(xValues[i], yValues[i]);
            }

            chart.Series.Add(series);

            chart.ChartAreas[0].RecalculateAxesScale();
            chart.Invalidate();
        }
        private void HitTargetButton_Click(object sender, EventArgs e)
        {
            if (isExploding || timer1.Enabled || stopped)
            {
                MessageBox.Show("Presione reinciar para ejecutar otro lanzamiento",
                               "Lanzamiento en espera",
                               MessageBoxButtons.OK,
                               MessageBoxIcon.Information);
                return;
            }
            int solutions = 0;
            initialBulletX = backForm.BulletLocation.X;
            initialBulletY = backForm.BulletLocation.Y;
            bouncingLeft = false;
            Point bullet = new Point(
                initialBulletX,
                initialBulletY
            );

            Point target = new Point(
                TargetPictureBox.Location.X,
                TargetPictureBox.Location.Y
            );

            int bestDX = -1, bestDY = -1;
            bool solutionFound = false;

            // Buscamos cualquier combinación que impacte. 
            // Aumentamos el rango a 150 para que siempre encuentre una ruta al target aunque esté lejos.
            for (int dx = 5; dx <= 150 && !solutionFound; dx++) 
            {
                for (int dy = 5; dy <= 150 && !solutionFound; dy++)
                {
                    if (SimulateTrajectory(bullet, target, dx, dy))
                    {
                        bestDX = dx;
                        bestDY = dy;
                        solutionFound = true;
                    }
                }
            }

            if (solutionFound)
            {
                deltaX = bestDX;
                deltaY = bestDY;
                trajectoryX0 = deltaX * -1;
                trajectoryY0 = deltaY * -1;
                velocityX = deltaX;
                velocityY = deltaY;
                t = 0;

                bounceCount = 0;
                bouncingLeft = false;
                targetHit = false; // REINICIAR FLAG
                maxHeight = 0;
                totalTime = 0;
                currentBounceData.Clear();
                bounceTimes.Clear();
                trajectoryPoints.Clear();
                ResetLaunchVariables();
                ClearDataLists();

                DeltaXYLabel.Text = $"ΔX: {deltaX} px, ΔY: {deltaY} px";

                timer1.Start();
                return;
            }

            MessageBox.Show("No se encontró trayectoria válida para alcanzar la nave desde esta posición. Intenta mover el cañón o la nave.", "Sin Solución", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        private bool SimulateTrajectory(Point start, Point target, int deltaX, int deltaY)
        {
            double simT = 0;
            double simTotalTime = 0;
            int simBounceCount = 0;
            double simTrajectoryX0 = deltaX * -1;
            double simTrajectoryY0 = deltaY * -1;
            double simVelocityX = deltaX;
            double simVelocityY = deltaY;
            int simInitialBulletX = start.X;
            int simInitialBulletY = start.Y;

            Rectangle targetBounds = new Rectangle(
                    target.X, target.Y,
                    TargetPictureBox.Width, TargetPictureBox.Height
            );
            Rectangle currentBounds = new Rectangle(
                start.X, start.Y,
                BulletPictureBox.Width, BulletPictureBox.Height
            );
            

            while (simTotalTime < 30.0)
            {
                double xt = simVelocityX * simT + simTrajectoryX0;
                double yt = (-0.5 * gravity * simT * simT) + (simVelocityY * simT) + simTrajectoryY0;

                Point currentPosition = new Point(
                    simInitialBulletX + (int)xt,
                    simInitialBulletY - (int)yt
                );

                currentBounds.Location = new Point(currentPosition.X, currentPosition.Y);
                
                Rectangle simBulletHitbox = GetSafeBounds(currentBounds, 5);
                Rectangle simTargetHitbox = GetSafeBounds(targetBounds, 25);

                if (simBulletHitbox.IntersectsWith(simTargetHitbox))
                {
                    return true;
                }

                if (
                currentBounds.Location.X < -currentBounds.Width ||
                currentBounds.Location.Y > this.ClientSize.Height ||
                simBounceCount > 4)
                {
                    return false;

                } else if (CheckCollision(currentBounds))
                {
                    simBounceCount++;
                    if (simBounceCount > 15) return false;
                    
                    // Ajustar posición para evitar quedar atrapado en el colisionador
                    string side = DetectCollisionSide(currentBounds);
                    if (side == "top") simInitialBulletY -= 5;
                    else if (side == "bottom") simInitialBulletY += 5;
                    else if (side == "left") simInitialBulletX -= 5;
                    else if (side == "right") simInitialBulletX += 5;

                    simTrajectoryX0 = 0;
                    simTrajectoryY0 = 0;
                    double impactVX = simVelocityX;
                    double impactVY = simVelocityY - gravity * simT;
                    HandleBounce(currentBounds, ref simInitialBulletX, ref simInitialBulletY, ref impactVX, ref impactVY, true);
                    simVelocityX = impactVX;
                    simVelocityY = impactVY;
                    simT = 0;

                }

                simTotalTime += 0.1;
                simT += 0.1; 
            }

            return false; 
        }
        private void RestartButton_Click(object sender, EventArgs e)
        {
            if (timer1.Enabled) timer1.Stop();
            if (isExploding)
            {
                EndExplosion();
            }
            else
            {
                BulletPictureBox.Location = backForm.BulletLocation;
                initialBulletX = BulletPictureBox.Location.X;
                initialBulletY = BulletPictureBox.Location.Y;
                BulletPictureBox.Visible = true;
            }

            ResetAllVariables();

            TargetPictureBox.Visible = true;
            trajectoryPoints.Clear();
            showingSavedTrajectory = false;
            this.Invalidate();
            SpawnTargetRandomly();
            stopped = false;
            timer2.Stop();
            DeltaXYLabel.Text = $"ΔX:, ΔY:";
        }

        private void ResetAllVariables()
        {
            t = 0;
            totalTime = 0;
            deltaX = 0;
            deltaY = 0;
            trajectoryX0 = 0;
            trajectoryY0 = 0;
            velocityX = 0;
            velocityY = 0;

            bounceCount = 0;
            bouncingLeft = false;
            targetHit = false;
            coefficientOfRestitution = 0.6; // Reducción del 40% (Rúbrica: punto 3)

            bounceTimes.Clear();

            maxHeight = 0;
            maxX = 0;
            maxY = 0;
            finalVelocityX = 0;
            finalVelocityY = 0;
            maxVelocity = 0;

            ClearDataLists();
            trajectoryPoints.Clear();
        }
        private void ClearDataLists()
        {
            timePoints.Clear();
            xPoints.Clear();
            yPoints.Clear();
            vxPoints.Clear();
            vyPoints.Clear();
        }

        private void ResetLaunchVariables()
        {
            maxX = 0;
            maxY = 0;
            maxHeight = 0;
            maxVelocity = 0;
            finalVelocityX = 0;
            finalVelocityY = 0;
        }
        private void ClearAllCharts()
        {
            var charts = new System.Windows.Forms.DataVisualization.Charting.Chart[]
            {
        XvsTChart, YvsTChart, XvsYChart, VXvsTChart, VYvsTChart, VvsTChart, AvsTChart
            };

            foreach (var chart in charts)
            {
                if (chart != null)
                {
                    chart.Series.Clear();
                    chart.ChartAreas.Clear();
                    chart.Invalidate();
                }
            }
        }
        public class LaunchSolution
        {
            public int DeltaX { get; set; }
            public int DeltaY { get; set; }
            public string Type { get; set; }
            public bool IsValid { get; set; }
            public double Score { get; set; }
        }
    }
}
