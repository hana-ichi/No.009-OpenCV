using OpenCvSharp;
using OpenCvSharp.Extensions;

namespace OpenCVStudy
{
    public partial class frmMain : Form
    {
        private Mat? _org; // 大元
        private Mat? _src; // Zoom後

        public frmMain()
        {
            InitializeComponent();

            // コントロールの設定
            nudZoom.Minimum = nudThreshold.Value = nudAreaFilter.Increment = 1;
            nudZoom.Maximum = 5;
            nudThreshold.Minimum = nudThreshold.Value = nudAreaFilter.Increment = 5;
            nudThreshold.Maximum = 255;
            nudAreaFilter.Minimum = nudAreaFilter.Value = nudAreaFilter.Increment = 5;
            nudAreaFilter.Maximum = 500;
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            richTextBox1.Font = new Font("MS Gothic", 9);

            // イベント設定
            btnCreate.Click += (s, e) => CreateBubbleImage();
            chkContour.CheckedChanged += (s, e) => UpdateImage();
            chkNumber.CheckedChanged += (s, e) => UpdateImage();
            cmbPseudo.SelectedIndexChanged += (s, e) => UpdateImage();
            nudZoom.ValueChanged += (s, e) => UpdateImage();
            nudAreaFilter.ValueChanged += (s, e) => UpdateImage();
            nudThreshold.ValueChanged += (s, e) => UpdateImage();

            // 泡画像生成
            CreateBubbleImage();
        }

        // 終了処理
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _src?.Dispose();
            base.OnFormClosing(e);
        }

        // 画像処理と画面のアップデート
        private void UpdateImage()
        {
            if (_org == null) return;

            var sw = System.Diagnostics.Stopwatch.StartNew();

            // Zoom処理で中心部分を切り出す
            var zoom = (double)nudZoom.Value;
            var roi = new Rect((int)(_org.Cols * (1 - 1 / zoom) / 2), (int)(_org.Rows * (1 - 1 / zoom) / 2), (int)(_org.Cols / zoom), (int)(_org.Rows / zoom));
            _src?.Dispose();
            _src = _org[roi].Resize(_org.Size(),0, 0, InterpolationFlags.Nearest);

            // Matクラス準備
            using var gray = new Mat();
            using var binary = new Mat(); 
            Cv2.CvtColor(_src, gray, ColorConversionCodes.BGR2GRAY);

            // ２値化
            var threshold = (double)nudThreshold.Value;
            Cv2.Threshold(gray, binary, threshold, 255, ThresholdTypes.Binary);

            // 表示用画像（Gray scale または 疑似カラー）
            using var colorBase = new Mat();
            if (cmbPseudo.Text == "Gray scale")
                Cv2.CvtColor(gray, colorBase, ColorConversionCodes.GRAY2BGR);
            else
            {
                ColormapTypes selectedMap = cmbPseudo.Text switch
                {
                   "Jet"    => ColormapTypes.Jet,
                   "Plasma" => ColormapTypes.Plasma,
                   _        => ColormapTypes.Magma
                };
                Cv2.ApplyColorMap(gray, colorBase, selectedMap);
            }
            
            // ２値化で消えた部分を黒く塗りつぶす
            colorBase.SetTo(Scalar.Black, ~binary); // 2値化で消えた部分を塗りつぶす

            // 輪郭取得 & 面積順に並べ替え
            Cv2.FindContours(binary, out var contours, out _, RetrievalModes.External, ContourApproximationModes.ApproxSimple);
            contours = contours.OrderBy(c => Cv2.ContourArea(c)).ToArray();

            // 重心と面積取得および輪郭表示
            var sb = new System.Text.StringBuilder();
            int count = 0;
            foreach (var contour in contours)
            {
                var moments = Cv2.Moments(contour);
                if (moments.M00 != 0)
                {
                    var cx = (int)(moments.M10 / moments.M00);
                    var cy = (int)(moments.M01 / moments.M00);
                    var area = Cv2.ContourArea(contour);
                    if (area >= int.Parse(nudAreaFilter.Text))
                    {
                        count++;
                        if(chkContour.Checked)
                            colorBase.DrawContours([contour], -1, Scalar.Lime, 2);
                        if (chkNumber.Checked)
                        {
                            string text = $"{count}";
                            var font = HersheyFonts.HersheySimplex;
                            double fontScale = zoom * 0.5;
                            int thickness = 2;
                            var textSize = Cv2.GetTextSize(text, font, fontScale, thickness, out var baseline);
                            var textOrigin = new OpenCvSharp.Point(cx - textSize.Width / 2, cy + textSize.Height / 2);
                            colorBase.PutText(text, textOrigin, font, fontScale, Scalar.White, thickness);
                        }
                        sb.AppendLine($"{count,3}, x: {cx,3}, y: {cx,3}, a: {area,4:F0}");
                    }
                    else
                        colorBase.DrawContours([contour], -1, Scalar.Black, -1);
                }
            }

            // 処理時間表示
            lblTime.Text = $"Time: {sw.ElapsedMilliseconds} ms";
            
            // カラーバー表示
            if (zoom == 1)
                DrawColorBar(colorBase, cmbPseudo.Text);

            // PictureBoxとRichTextBoxに結果を表示
            richTextBox1.Text = sb.ToString();
            pictureBox1.Image?.Dispose();
            pictureBox1.Image = BitmapConverter.ToBitmap(colorBase);

            // 処理時間表示
            lblTime2.Text = $"Time: {sw.ElapsedMilliseconds} ms";
        }

        // 泡画像を生成
        private void CreateBubbleImage(int width = 640, int height = 480)
        {
            // 背景を暗く設定
            var mat = new Mat(height, width, MatType.CV_8UC3, Scalar.Black);

            // 泡生成
            var rand = new Random();
            int createdCount = 0;
            int attempts = 0;
            while (createdCount < 100 && attempts < 2000)
            {
                attempts++;

                // 基本のサイズ
                var baseSize = rand.Next(5, 25);
                var aspect = 0.5 + rand.NextDouble() * 0.5;
                var size = new OpenCvSharp.Size(baseSize, (int)(baseSize * aspect));
                var center = new OpenCvSharp.Point(rand.Next(30, width - 30 - 50), rand.Next(30, height - 30));
                var angle = rand.Next(0, 180); // 回転角度もランダムに

                // 重なりチェック（中心点の色を確認）
                if (mat.At<Vec3b>(center.Y, center.X).Item0 > 30) continue;

                // 楕円を描画（塗りつぶしは thickness: -1）
                var brightness = rand.Next(20, 255);
                Cv2.Ellipse(mat, center, size, angle, 0, 360, new Scalar(brightness, brightness, brightness, 0), -1);

                createdCount++;
            }

            // _orgに設定
            _org?.Dispose();
            _org = mat;
            UpdateImage();
        }

        // カラーバーを表示する
        private void DrawColorBar(Mat target, string mode)
        {
            int barWidth = 30;

            // 縦方向グラデーションを作成
            using var scaleGray = new Mat(target.Rows, barWidth, MatType.CV_8UC1);
            for (int y = 0; y < scaleGray.Rows; y++)
            {
                // 上が255、下が0になるように値をセット
                byte val = (byte)(255 - (y * 255 / scaleGray.Rows));
                scaleGray.Row(y).SetTo(new Scalar(val));
            }

            // モードに合わせて着色
            using var scaleColor = new Mat();
            if (mode == "Gray scale")
                Cv2.CvtColor(scaleGray, scaleColor, ColorConversionCodes.GRAY2BGR);
            else
            {
                ColormapTypes selectedMap = mode switch
                {
                    "Plasma" => ColormapTypes.Plasma,
                    "Magma" => ColormapTypes.Magma,
                    _ => ColormapTypes.Jet
                };
                Cv2.ApplyColorMap(scaleGray, scaleColor, selectedMap);
            }

            // 貼り付け先（ROI：関心領域）を決めてコピー
            var rect = new OpenCvSharp.Rect(target.Cols - barWidth, 0, barWidth, target.Rows);
            using var roi = new Mat(target, rect);
            scaleColor.CopyTo(roi);

            // 枠線と文字
            target.Rectangle(rect, Scalar.White, 1);
            target.PutText("255", new OpenCvSharp.Point(rect.X - 35, 20), HersheyFonts.HersheySimplex, 0.5, Scalar.White, 1);
            target.PutText("0", new OpenCvSharp.Point(rect.X - 20, target.Rows - 10), HersheyFonts.HersheySimplex, 0.5, Scalar.White, 1);
        }
    }
}
