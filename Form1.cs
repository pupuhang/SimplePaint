using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace SimplePaint
{
    public partial class Form1 : Form
    {
        enum ToolType { Line, Rectangle, Circle }

        private ToolType currentTool = ToolType.Line;
        private Color currentColor = Color.Black;
        private int currentLineWidth = 2;
        private Bitmap canvasBitmap; // 실제 그림이 저장되는 캔버스
        private Graphics canvasGraphics; // Bitmap에 도형을 그리는 객체
        private bool isDrawing = false; // 드래그 중인지 확인
        private Point startPoint; // 드래그 시작 좌표
        private Point endPoint; // 드래그 현재/끝 좌표
        private float zoomRate = 1.0f; // 확대/축소 비율

        public Form1()
        {
            InitializeComponent();
            canvasBitmap = new Bitmap(picCanvas.Width, picCanvas.Height); // PictureBox 크기만큼 캔버스 생성
            canvasGraphics = Graphics.FromImage(canvasBitmap); // 캔버스에 그릴 Graphics 객체 생성
            canvasGraphics.Clear(Color.White); // 초기 캔버스 배경 흰색 설정
            picCanvas.Image = canvasBitmap; // PictureBox에 캔버스 표시
            trbZoom.Value = 100; // 확대/축소 기본값 100%

            cmbColor.SelectedIndex = 0; // 기본 색상 선택

        }

        private void btnLine_Click(object sender, EventArgs e)
        {
            currentTool = ToolType.Line; // 현재 도형을 직선으로 변경
        }

        private void btnRectangle_Click(object sender, EventArgs e)
        {
            currentTool = ToolType.Rectangle; // 현재 도형을 사각형으로 변경
        }

        private void btnCircle_Click(object sender, EventArgs e)
        {
            currentTool = ToolType.Circle; // 현재 도형을 원으로 변경
        }

        private void cmbColor_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (cmbColor.SelectedIndex) // 콤보박스 선택 번호에 따라 색상 변경
            {
                case 0:
                    currentColor = Color.Black;
                    break;
                case 1:
                    currentColor = Color.Red;
                    break;
                case 2:
                    currentColor = Color.Blue;
                    break;
                case 3:
                    currentColor = Color.Green;
                    break;
                default:
                    currentColor = Color.Black;
                    break;
            }
        }

        private void trbLineWidth_ValueChanged(object sender, EventArgs e)
        {
            currentLineWidth = trbLineWidth.Value; // 현재 선 두께 반영
        }

        private void picCanvas_MouseDown(object sender, MouseEventArgs e)
        {
            isDrawing = true; // 드래그 시작
            startPoint = GetCanvasPoint(e.Location); // 확대 비율 반영 시작 좌표
            endPoint = startPoint;
        }

        private void picCanvas_MouseMove(object sender, MouseEventArgs e)
        {
            if (!isDrawing) return; // 드래그 중이 아니면 무시

            endPoint = GetCanvasPoint(e.Location); // 확대 비율 반영 현재 좌표
            picCanvas.Invalidate(); // Paint 이벤트로 미리보기 갱신
        }

        private void picCanvas_MouseUp(object sender, MouseEventArgs e)
        {
            if (!isDrawing) return; // 드래그 중이 아니면 무시

            isDrawing = false; // 드래그 종료
            endPoint = GetCanvasPoint(e.Location); // 확대 비율 반영 끝 좌표

            using (Pen pen = new Pen(currentColor, currentLineWidth)) // 선택된 색상과 두께 적용
            {
                DrawShape(canvasGraphics, pen, startPoint, endPoint); // Bitmap에 도형 확정
            }

            picCanvas.Invalidate(); // 화면 갱신
        }

        private void picCanvas_Paint(object sender, PaintEventArgs e)
        {
            if (!isDrawing) return; // 드래그 중일 때만 미리보기

            Point previewStart = new Point(
                (int)(startPoint.X * zoomRate),
                (int)(startPoint.Y * zoomRate)
            );

            Point previewEnd = new Point(
                (int)(endPoint.X * zoomRate),
                (int)(endPoint.Y * zoomRate)
            );

            using (Pen previewPen = new Pen(currentColor, currentLineWidth * zoomRate))
            {
                DrawShape(e.Graphics, previewPen, previewStart, previewEnd); // 확대/축소된 화면 좌표로 미리보기
            }

        }
        private void DrawShape(Graphics g, Pen pen, Point p1, Point p2)
        {
            Rectangle rect = GetRectangle(p1, p2); // 두 점으로 사각형 영역 계산

            switch (currentTool) // 선택된 도형에 따라 그리기
            {
                case ToolType.Line:
                    g.DrawLine(pen, p1, p2);
                    break;

                case ToolType.Rectangle:
                    g.DrawRectangle(pen, rect);
                    break;

                case ToolType.Circle:
                    g.DrawEllipse(pen, rect);
                    break;
            }
        }
        private Rectangle GetRectangle(Point p1, Point p2)
        {
            return new Rectangle(
                Math.Min(p1.X, p2.X), // 왼쪽 위 X 계산
                Math.Min(p1.Y, p2.Y), // 왼쪽 위 Y 계산
                Math.Abs(p1.X - p2.X), // 너비 계산
                Math.Abs(p1.Y - p2.Y) // 높이 계산
            );
        }

        private void btnSaveFile_Click(object sender, EventArgs e)
        {
            if (canvasBitmap == null) // 저장할 캔버스 검사
            {
                MessageBox.Show("저장할 그림이 없습니다.");
                return;
            }
            using (SaveFileDialog dlg = new SaveFileDialog())
            {
                dlg.Title = "그림 저장";
                dlg.Filter = "PNG 파일|*.png|JPG 파일|*.jpg|BMP 파일|*.bmp";
                dlg.FileName = "drawing.png";

                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    ImageFormat format = ImageFormat.Png; // 기본 저장 형식

                    if (dlg.FilterIndex == 1) // PNG 선택
                    {
                        format = ImageFormat.Png;
                    }
                    else if (dlg.FilterIndex == 2) // JPG 선택
                    {
                        format = ImageFormat.Jpeg;
                    }
                    else if (dlg.FilterIndex == 3) // BMP 선택
                    {
                        format = ImageFormat.Bmp;
                    }

                    canvasBitmap.Save(dlg.FileName, format); // 선택한 형식으로 이미지 저장
                    MessageBox.Show("이미지 저장이 완료되었습니다.");
                }
            }
        }

        private void btnOpenFile_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dlg = new OpenFileDialog())
            {
                dlg.Filter = "이미지 파일|*.png;*.jpg;*.jpeg;*.bmp";

                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    Image loadedImage = Image.FromFile(dlg.FileName); // 선택한 이미지 읽기

                    canvasGraphics?.Dispose(); // 기존 Graphics 정리
                    canvasBitmap?.Dispose(); // 기존 Bitmap 정리

                    canvasBitmap = new Bitmap(loadedImage); // 불러온 이미지를 새 캔버스로 사용
                    canvasGraphics = Graphics.FromImage(canvasBitmap); // 새 캔버스에 그릴 Graphics 생성

                    loadedImage.Dispose(); // 원본 이미지 파일 잠금 방지

                    zoomRate = 1.0f; // 확대 비율 초기화
                    trbZoom.Value = 100; // TrackBar를 100%로 되돌림

                    ApplyZoom(); // 이미지 크기와 확대 비율을 화면에 반영
                }
            }

        }
        private void ApplyZoom()
        {
            if (canvasBitmap == null) return; // 캔버스 없음 검사

            int zoomWidth = (int)(canvasBitmap.Width * zoomRate); // 확대/축소 너비 계산
            int zoomHeight = (int)(canvasBitmap.Height * zoomRate); // 확대/축소 높이 계산

            picCanvas.SizeMode = PictureBoxSizeMode.StretchImage; // PictureBox 크기에 맞춰 이미지 표시
            picCanvas.Size = new Size(zoomWidth, zoomHeight); // 확대/축소된 크기로 PictureBox 변경
            picCanvas.Image = canvasBitmap; // 현재 캔버스 표시
            picCanvas.Invalidate(); // 화면 갱신

        }

        private void trbZoom_ValueChanged(object sender, EventArgs e)
        {
            zoomRate = trbZoom.Value / 100.0f; // TrackBar 값을 확대 비율로 변환
            ApplyZoom(); // 확대/축소 반영
        }
        private Point GetCanvasPoint(Point mousePoint)
        {
            return new Point(
                (int)(mousePoint.X / zoomRate), // 실제 캔버스 X 좌표 변환
                (int)(mousePoint.Y / zoomRate) // 실제 캔버스 Y 좌표 변환
            );
        }
    }
}

