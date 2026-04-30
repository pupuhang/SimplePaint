# (C# 코딩) SimplePaint

## 개요
- C# 프로그래밍 학습
- 1줄 소개: 도형을 선택하고 캔버스 위에 그림을 그릴 수 있는 그림판 프로그램
- 사용한 플랫폼:
- C#, .NET Windows Forms, Visual Studio, GitHub
- 사용한 컨트롤:
- Label, GroupBox, Button, ComboBox, TrackBar, PictureBox
- 사용한 기술과 구현한 기능:
- GroupBox를 이용하여 도형 선택, 색상 선택, 선 두께 영역 구분
- Button을 이용하여 직선, 사각형, 원 도형 선택 기능 구현
- Button의 Image 속성을 이용하여 도형 선택 버튼에 이미지 표시
- ComboBox를 이용하여 Black, Red, Blue, Green 색상 선택 기능 구현
- TrackBar를 이용하여 선 두께 선택 기능 구현
- PictureBox를 이용하여 그림이 그려질 캔버스 영역 구성
- 열기 버튼과 저장 버튼 배치 
- Bitmap을 사용하여 실제 그림이 저장되는 캔버스를 생성하는 기능 구현
- Graphics를 사용하여 Bitmap 위에 직선, 사각형, 원을 그리는 기능 구현
- MouseDown, MouseMove, MouseUp 이벤트를 사용하여 마우스 드래그 그리기 기능 구현
- Paint 이벤트를 사용하여 드래그 중인 도형 미리보기 기능 구현
- SaveFileDialog를 사용하여 이미지 저장 대화상자를 여는 기능 구현
- ImageFormat을 사용하여 PNG, JPG, BMP 형식으로 그림을 저장하는 기능 구현
- canvasBitmap.Save()를 사용하여 현재 캔버스의 그림을 파일로 저장하는 기능 구현

## 실행 화면 (과제1)
- 코드의 실행 스크린샷과 구현 내용 설명
![실행화면](img/1.png)

- 구현한 내용 (위 그림 참조)
- UI 구성 : Label, GroupBox, Button, ComboBox, TrackBar, PictureBox를 배치하여 그림판 기본 화면 구성
- 도형 선택 : 직선, 사각형, 원 버튼을 만들고 각 버튼에 도형 이미지를 표시
- 색상 선택 : ComboBox를 사용하여 Black, Red, Blue, Green 중 하나를 선택할 수 있도록 구현
- 선 두께 선택 : TrackBar를 사용하여 선 두께를 1부터 10까지 선택할 수 있도록 구현
- 캔버스 영역 : PictureBox를 배치하여 이후 그림이 그려질 영역을 구성

## 실행 화면 (과제2)
- 코드의 실행 스크린샷과 구현 내용 설명
![실행화면](img/2.png)

- 구현한 내용 (위 그림 참조)
- 마우스 드래그로 도형을 그릴 수 있도록 구현
- MouseDown 이벤트에서 도형의 시작 좌표가 저장되도록 구현
- MouseMove 이벤트에서 드래그 중인 마우스 위치를 갱신하고 도형 미리보기가 표시되도록 구현
- MouseUp 이벤트에서 선택한 도형이 Bitmap 캔버스에 실제로 그려지도록 구현
- Paint 이벤트를 사용하여 드래그 중인 도형을 화면에 임시로 표시하도록 구현
- DrawShape 메서드를 사용하여 직선, 사각형, 원 그리기 기능을 공통으로 처리
- GetRectangle 메서드를 사용하여 어느 방향으로 드래그해도 사각형과 원이 정상적으로 그려지도록 구현

## 실행 화면 (과제3)
- 코드의 실행 스크린샷과 구현 내용 설명
![실행화면](img/3.png)

- 구현한 내용 (위 그림 참조)
- 저장 버튼을 누르면 SaveFileDialog가 열리도록 구현
- 그려진 그림을 이미지 파일로 저장할 수 있도록 구현
- PNG, JPG, BMP 세 가지 이미지 형식을 선택하여 저장할 수 있도록 구현
- 저장할 그림이 없을 경우 안내 메시지가 표시되도록 구현