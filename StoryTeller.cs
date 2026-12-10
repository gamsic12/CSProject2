using System;
using System.Collections.Generic;
using System.Text;

namespace CSPractice
{
	class StoryTeller
	{
		//변수 만드는 법:
		//자료형 이름;

		//변수에다가 값을 저장하는 법!
		//이름 = 값;

		//myCharacter는 게임하는 내내 써야 하잖아요!
		//키 입력 한 번 받으면 게임 내내 그 키 입력 하나만 가지고 쓰나요?
		//변수라고 하는 것은 "생명주기"가 있다
		//위치에 따라서 달라지게 돼요!
		//함수 안에 만드는 경우				 : 해당 함수에서만! (지역변수)
		//클래스 안에 만드는 경우 (함수들 위에) : 해당 클래스 안에서만 (멤버변수)
		static Character myCharacter;


		public static void Request()
		{
			Title(); //일단 게임 시작할 때에 타이틀 화면에서 부터!
		}

		//스토리텔러가 하는 역할?
		//이야기를 진행시켜줄 수 있어요!
		static void Talk(string text)
		{
			Console.WriteLine(text);
		}

		static void WaitForTime(int milliseconds)
		{
			//컴퓨터는 계속 돌아야 해요! 뇌도 계속 돌죠!
			//컴퓨터를 멈추게 하는 방법! => 재워요
			//컴퓨터는 얼마나 오래 잘까? 밀리 세컨드 단위! (1/1000)초
			//1000/30 => 33밀리세컨드 => 30프레임으로 도는 거
			//1000/60 => 16밀리세컨드 => 60프레임 근처로 도는 거!
			Thread.Sleep(milliseconds);
		}

		static bool WaitForNext()
		{
			//				\n : newLine : 엔터
			Console.WriteLine("\n[Space나 Enter 눌러 다음으로 (Esc : 타이틀로)]");

			bool result;

			result = KeyInput();
			//if (result == false)
			if (!result) Title();
			else Console.Clear();
			return result;
		}
		
		//KeyInput은 결과를 "확인" 또는 "취소"로 봐보기도 해볼게요!
		static bool KeyInput()
		{
			switch(Console.ReadKey().Key)
			{
				case ConsoleKey.Escape:
					return false;
				case ConsoleKey.Spacebar:
				case ConsoleKey.Enter:
					return true;
				default:
					return KeyInput(); //키 입력을 또 해보고 그 결과로 알려줄게!
			}
		}

		static int WaitForNumber()
		{
			// Try시리즈는 되냐 마냐를 알려주기도 하지만
			// 결과물 자체도 튀어나옴! => 받아줄 준비를 해야 해요!
			// 우체국 가는 길 아시나요? : 알아
			// 우체국 가는 길을 저에게 알려주실 수 있나요? : 있어
			// 그 사람에게서 결과값을 끌어내야 합니다!
			// out
			// 튀어나오는 값을 받아줄 공간!
			//만약 콘솔에서 입력한 문장을 정수로 파싱해서 result에 넣어 주는 시도가 성공했다면!
			if(int.TryParse(Console.ReadLine(), out int result))
			{
				return result;
			}
			else //실패했으니까
			{
				return 0; //0이야!
			}
		}

		static void Title()
		{
			Console.Clear();
			Console.WriteLine("=================================");
			Console.WriteLine("======     Monga Story     ======");
			Console.WriteLine("=================================");
			Console.WriteLine("[1 : Game Start]");
			Console.WriteLine("[2 : Exit]");
			switch (WaitForNumber())
			{
				case 1:
					Intro();
					break;
				case 2:
					Console.WriteLine("[정말 나가시겠습니까?]");
					Console.WriteLine("[1 : Confirm]");
					Console.WriteLine("[2 : Cancel]");
					switch (WaitForNumber())
					{
						case 1: return; //리턴! => 반환값이 없는데 리턴을 => 여기서 끝내라!
					}
					break;
			}

			Title();
			//Title의 맨 마지막에 Title을 실행해줌!
			//무한히 반복합니다!
			//재귀함수

			//break : 각 case의 마지막! 마침표!
			//switch안에 switch가 있어서 안쪽 break는 무슨 일을 할까?
			//정말 나가시겠습니까? 하면 안쪽만 break되는 게 아니라 바깥쪽에도 영향을 줘야 한다!
			//return
			//결과값!
			// => 의미!
			//수학 문제를 풀다가 중간에 확실한 결과가 나왔어요!
			// => 답을 적어 낸 다음에 다음 문제로 넘어간다!
			//프로그래밍에선 시간 제한이 있어서 빨리 넘어가는 게 중요해요!
			//게임에서 전체 문제를 푸는 데 걸리는 시간 => 몇 초까지 대충 허용해주는 걸까
			//0.016667초 => 60FPS
			//144fps 0.00694
			//240fps 0.00416
			//return을 사용해주면 함수를 더 실행하지 않고 멈춰버림!
		}

		static Angel CreateAngel()
		{
			Angel result = new();

			return result;
		}
		static Devil CreateDevil()
		{
			Devil result = new();

			return result;
		}
		static Human CreateHuman()
		{
			Human result = new();

			return result;
		}

		static void Intro()
		{
			Console.Clear();
			Talk("옛날 옛날 아주 먼 옛날에");
			WaitForTime(2000);
			Talk("천사와 악마의 전쟁이 있었다");

			WaitForNext();

			Talk("아직까지도 한창 진행중인 대전쟁은");
			WaitForTime(2000);
			Talk("이제 당신 앞에도 놓여져 있다.");
			WaitForTime(1000);
			Talk("당신은 어느 쪽의 손을 들어줄 것인가?");

			Talk("[0 : 천사]");
			Talk("[1 : 악마]");
			Talk("[2 : 인간]");
			int choice = WaitForNumber();

			//if문이긴 한데, 조건이 딱 떨어지는 경우!
			//case별로 조정하는 방법!
			switch(choice)
			{
				//각각의 캐릭터 만드는 기능을 별도로 만들어주신 다음에
				//여기에서 불러서 써보세요! Talk()를 부르는 것처럼!
				case 0:
					Talk("천사를 고르셨습니다.");
					myCharacter = CreateAngel();
					break;
				case 1:
					Talk("악마를 고르셨습니다.");
					myCharacter = CreateDevil();
					break;
				case 2:
					Talk("인간을 고르셨습니다.");
					myCharacter = CreateHuman();
					break;
				default://특정한 케이스에 해당하지 않는 경우! 
					break;
			}
		}


	}
}
