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

## 실행 화면 (과제1)
- 코드의 실행 스크린샷과 구현 내용 설명
![실행화면](img/1.png)

- 구현한 내용 (위 그림 참조)
- UI 구성 : Label, GroupBox, Button, ComboBox, TrackBar, PictureBox를 배치하여 그림판 기본 화면 구성
- 도형 선택 : 직선, 사각형, 원 버튼을 만들고 각 버튼에 도형 이미지를 표시
- 색상 선택 : ComboBox를 사용하여 Black, Red, Blue, Green 중 하나를 선택할 수 있도록 구현
- 선 두께 선택 : TrackBar를 사용하여 선 두께를 1부터 10까지 선택할 수 있도록 구현
- 캔버스 영역 : PictureBox를 배치하여 이후 그림이 그려질 영역을 구성

