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

        public Form1()
        {
            InitializeComponent();
            canvasBitmap = new Bitmap(picCanvas.Width, picCanvas.Height); // PictureBox 크기만큼 캔버스 생성
            canvasGraphics = Graphics.FromImage(canvasBitmap); // 캔버스에 그릴 Graphics 객체 생성
            canvasGraphics.Clear(Color.White); // 초기 캔버스 배경 흰색 설정
            picCanvas.Image = canvasBitmap; // PictureBox에 캔버스 표시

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
            startPoint = e.Location; // 시작 좌표 저장
            endPoint = e.Location; // 현재 좌표 초기화
        }

        private void picCanvas_MouseMove(object sender, MouseEventArgs e)
        {
            if (!isDrawing) return; // 드래그 중이 아니면 무시

            endPoint = e.Location; // 현재 마우스 좌표 갱신
            picCanvas.Invalidate(); // Paint 이벤트로 미리보기 갱신
        }

        private void picCanvas_MouseUp(object sender, MouseEventArgs e)
        {
            if (!isDrawing) return; // 드래그 중이 아니면 무시

            isDrawing = false; // 드래그 종료
            endPoint = e.Location; // 끝 좌표 저장

            using (Pen pen = new Pen(currentColor, currentLineWidth)) // 선택된 색상과 두께 적용
            {
                DrawShape(canvasGraphics, pen, startPoint, endPoint); // Bitmap에 도형 확정
            }

            picCanvas.Invalidate(); // 화면 갱신
        }

        private void picCanvas_Paint(object sender, PaintEventArgs e)
        {
            if (!isDrawing) return; // 드래그 중일 때만 미리보기

            using (Pen previewPen = new Pen(currentColor, currentLineWidth)) // 미리보기용 펜
            {
                DrawShape(e.Graphics, previewPen, startPoint, endPoint); // 화면에만 임시 도형 표시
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
    }
}
