using System;
using System.Collections.Generic;
using System.Text;

namespace CSPractice
{
	class Branch
	{
		//분기를 나누기!
		//소설이나 영화에서 분기가 나뉘는 경우
		//세계관이 분기되는 사건
		//Everything Everywhere All at Once;
		//Marble => Multiverse
		//Legend of Zelda : Time of Ocarina
		//시간의 용사 (링크)
		//회귀가 가능함! << 문제
		//마왕 세계를 침략 => 링크는 애기 => 못물리침 응애
		//7년동안 링크가 봉인 => 나이만 먹음 => 마왕을 물리침 => 마을이 돌아오나?
		//7년 전으로 7년 후로 왔다갔다하는게 핵심 기믹
		//7년 전으로 가서 마왕을 저지

		//					시간의 용사 전설 O       나중에 다른 링크
		//7년 후 용사 승리 : 용사가 없어 => 마왕 부활 => 망함
		//7년 후 용사 패배 : 망함 => 나중에 다른 링크
		//용사 귀환 : 마왕 저지 => 시간의 용사 전설 X => 링크가 외롭게 늙어죽음

		//if story

		//static => 정적
		//스태틱 단검 => 고정된 단검? => 정전기 단검
		//정적인? => 고정되어 있다?    
		//								V
		//HideonBush.ShowStatus() => 페이커의 스테이터스 보여주기
		//정적인 기능은 "누구의"를 표시하지 않는 기능!
		//주인 없이도 작동할 수 있는 기능!
		public static void Start()
		{
			//Akali는 캐릭터인가요? => 네 ㅎㅎ
			//hideOnBush는 Character자료형을 받을 수 있는 친구라서
			//Character의 일종인 Akali도 받을 수 있다!
			Character hideOnBush = new Ahri();
			Character madLife;

			//이제 해설을 해봅시다!
			//만약 페이커가 아칼리라면 => 뭐라고 말할까?
			//페이커가 아칼리를 고른 세계선
			if (hideOnBush is Akali)
			{
				Console.WriteLine("아칼리 골랐습니다");
			}
			//~이 아니라 페이커가 아리라면
			else if(hideOnBush is Ahri)
			{
				Console.WriteLine("페이커가 아리함");
			}
			else //위에 연결된거 싹 다 아니라는데?
			{
				//페이커가 무자원 캐릭터를 골랐음
				//if (hideOnBush is not ManaCharacter and EnergyCharacter)
				if (hideOnBush is not (ManaCharacter or EnergyCharacter))
				{
					Console.WriteLine("세상에");
				}
				else //페이커가 마나캐릭터나 기력캐릭터를 골랐을 때!
				{
					Console.WriteLine("일반적인 캐릭터 중 하나를 고름");
				}
			}

			// is / isn't
			// A is B
			// A isn't B
			// 답은 어떤 것들이 나올 수 있을까?
			// 페이커 아칼리 고름? => 응 / 아니
			// 명제					 참 / 거짓
			//						True/ False
			//boolean : George Boole이라는 사람이 True / False를 수학으로 체계적으로 만듦
			//			부울 대수 => True / False를 대표적으로 부울 이라고 부르기로 했음!
			bool isAkali  = hideOnBush is Akali;
			bool isAhri   = hideOnBush is Ahri;
			bool isNoCost = hideOnBush is not ManaCharacter and EnergyCharacter;

			//if(조건)
			//{
			//	내용
			//}

			if		(isAkali)	{ Console.WriteLine("아칼리 골랐습니다"); }
			else if (isAhri)	{ Console.WriteLine("페이커가 아리함"); }
			else
			{
				if (isNoCost)	{ Console.WriteLine("세상에"); }
				else			{ Console.WriteLine("일반적인 캐릭터 중 하나를 고름"); }
			}
		}

		//enum은 string과의 차이!
		//string은 제가 직접 "글"을 쓴 거라서 실제 프로그램에서도 "글"을 모두 인식!
		//enum은 저는 글을 쓴 거예요! 구분하기 쉬우라고! 
		//Orc라고 하는 구분을 써놓았다고 한다면!
		//컴퓨터는 이거를 그대로 Orc라고 적어놓고 있는 게 아니에요!
		//컴퓨터는 계산기잖아요? 컴퓨터가 다루기 제일 좋은 형태? => 숫자
		//저는 애초에 구분할 때에도 숫자로 써주면 좋지 않을까?
		//마인크래프트에서 264가 뭘까? => 다이아몬드
		//264만 듣고 다이아인 줄 유추할 수가 => 없다!
		//지금 제가 Species를 보고 있어서 2번이 어떤 종족이냐? => Elf
		//나중엔 개발하다가 개판
		//그래서 enum이라고 하는 "컴퓨터는 숫자로 보지만, 나는 글자로 표현하는"
		//저는 264를 알 필요는 없지만, 다이아는 알 필요가 있음!

		//     계층! => 신분제
		//              지식인/ 노동층/ 불가촉천민/ 상인, 농민, 수공업자/전사, 왕족
		//     India => 브라만, 수드라, 달릿,        바이샤,            크샤트리아
		//     각 계급을 나열하고 있었죠?
		//				enumerate
		public enum Hierarchy
		{
			Dalit, Shudra, Vaishya, Kshatriya, Brahmin
		}


		public enum Species
		{
			Orc, Human, Elf, Dwarf, Dragon
		}

		public static void Specify()
		{
			Species mySpecies = Species.Orc;
			Hierarchy myClass = Hierarchy.Vaishya;
			//게임을 플레이할 때 종족의 차이
			//상황에 따라서 "변화"가 필요할 수 있다!
			//전투 모드와 일상 모드 => 전환 (switch)
			int money = (mySpecies, myClass) switch
			{
				//앞에 있는게 무엇이든, 달릿이라면 0원! => 앞에서부터 많이 나올 것 같은 구분, 쉽게 계산 가능한 것!
				(_, Hierarchy.Dalit) => 0,

				// _ 언더바 : 무시한다
				//오크라면,무시하고 => 0원
				(Species.Orc, _) => 0,

				//  드래곤은           바이샤 이상
				(Species.Dragon, >= Hierarchy.Vaishya) => 1000,
				(Species.Dragon, Hierarchy.Shudra) => 100,
				(Species.Dragon, _) => 0, //항상 위에서부터 무언가를 계산하기 때문에!
										  //조금 더 큰 범위나 중요한 구분을 먼저 해주세요!
										  //나머지를 놓는 건 맨 마지막에!

				(Species.Human, Hierarchy.Brahmin or Hierarchy.Kshatriya) => 9999,
				(Species.Human, _) => 200,
				(Species.Elf or Species.Dwarf, Hierarchy.Kshatriya or Hierarchy.Shudra or _) => 500,

				//switch는 기본적으로 "내가 다 정의하지 못할 듯?"을 전제로 깔아보죠!
				//지금 가지고 있는 것들도 있지만, 게임 업데이트하다보면.. 직업이 늘어나게 되는 거죠?
				//앞으로 늘어날 모든 캐릭터들을 알고 정의할 수 있을까?
				//Default값을 쓸 수 있는 방안!
				_ => 0
			};
		}


		public static void Welfair()
		{
			//글자를 읽을 수 있구나!
			//f(x) = x + 1
			//g(x) = 2x
			//f(g(1)) =   g(1) + 1 = 3
			//			(2 * 1) + 1 = 3
			//정수 나이는 정수의 변환한 것
			int age = int.Parse(Console.ReadLine());

			// 18이상 34이하
			// 18 <= age <= 34

			// 글면.. ||를 몰라도 되었던 거 아닌가?

			// 18미만 34초과 => 양 끝단에 있는 대상!
			//  age < 18    34 < age
			if (age < 18 || 34 < age)
			{
				Console.WriteLine("굿");
			}
			else
			{
				Console.WriteLine("뱃");
			}
			//  이 글자들은 바꾸지 않고
			//  18세 이상 34세 이하로 바꿔볼 수 있지 않을까?
			//  !(  age < 18  ||   34 < age )
			//   (!(age < 18) && !(34 < age))
			// 게임에서 스킬이 나갈 수 있는지 체크하기!
			// 프로그래밍을 할 때에는 이런 식으로 미리 끝내는 방법!
			// 가드절 (Guard Clause)
			// 조기 반환 (Early Return)
			//     마나가없고 무제한도 아닐 때
			// if(!hasMana && !unlimitedMana) 끝내기!

			// if(hasMana || unlimitedMana)
			//    마나가 있거나 무제한이다 => 사용할 수 있다!
			// if(!(hasMana || unlimitedMana))
			//   반대! => 사용할 수 없다!

			// 예외 처리

			// 드 모르간의 법칙이라고 부릅니다!
		}

		//bool에 대해서 더 알아보기!
		//부울 대수! => Algebra
		//     숫자를 쓰는 게 아니라, 문자를 사용해서 실제 계산을 하는 게 아니라
		//							논리 관계나 계산 규칙
		//조건을 계산하는 방법들!
		public static void Conditions()
		{
			//파티원을 구합시다
			//조건을 여러개 다는 걸 생각해보죠!
			//던전의 렙제 20
			//전투력 1000?
			int level = 30;
			int power = 1440;

			//character : 문자 : 단일 글자 => 쓸 일이..ㅎㅎ
			//								체스게임은 좀 씀 (이니셜)
			//string	: 선 => 길쭉한 것!
			//			  문자하나를 쓰는 게 아니라 문자를 길~게 나열해서 쓴다
			//			  문자의 나열 => 문자열
			//            콘솔에서 읽어온 값 (유저의 입력을 컴퓨터가 읽는다!)
			Console.WriteLine("파티장 : 레벨을 알려주십시오.");
			Console.Write("나 : ");
			string input = Console.ReadLine();

			// '0'이라는 글자는 숫자로 표시하면 48 (Ascii 기준)
			// 변환할 수 있는 기준!
			// A를 B형식으로 변환한다! Parsing!
			//     정수의 파싱 기능
			level = int.Parse(input);

			Console.WriteLine("파티장 : 템렙은요?");
			Console.Write("나 : ");
			input = Console.ReadLine();
			power = int.Parse(input);

			//과제!
			//복지 혜택
			//청년 복지
			//나이에 대한 범위들이 있어요!
			//청년이 아닌 나이! 청년보다 어릴수도 있고, 더 나이가 있을 수도 있어요!
			//복지혜택을 찾아보시고 한번 코드로 만들어보기!

			//레벨 제한을 조금 더 빡빡하게 봐봅시다!
			//10보다 크다 그리고 30보다 작거나 같다
			//10 < level <= 30
			if (10 < level && level <= 30 && power >= 1000)
			{
				Console.WriteLine("파티장이 초대를 승낙하셨습니다.");
			}
			else
			{

			}


			// True or False
			// +-*/ 연산자!
			// ⊗A		 = 단항 연산자
			// A ⊗ B		 = 이항 연산자
			// A ⊗ B ⊗ C = 삼항 연산자

			// f(A) = -A
			// f(2) = -2
			// f(-3)=  3
			// 조건에도 마이너스랑 비슷한 친구가 있을 수 있지 않을까?
			// True  => False
			// False => True

			// isDead 캐릭터가 죽었다면
			// 캐릭터가 살아있을 때에 행동을 해야 함!
			// not isDead
			// !isDead => 살아있다!

			// 존재하다! << 존재를 인식할 수 있을까?
			// 컴퓨터에서 모든 내용은 0과 1로 되어 있다고 했어요!
			// 존재하지 않는 대상을 보고 있다! 메모리에는 뭐가 적혀있을까요?
			// > 모든 메모리가 0이 되어 있는 상태로 볼 수 있지 않을까?
			// 존재하는 대상을 보고 있다! 스톱워치! => 만들자마자 작동하나요?
			// 스톱워치에는 분 초 밀리초 정보가 있다고 해봅시다!
			//             0  0  0  ?? 메모리가 모두 0인데요?
			// > 스톱워치도 모든 메모리가 0인게 아닌가?
			// 어떻게 구분해야 할까?
			// 사물함을 생각해봅시다.
			// 메모리는 아주 거대한 저장공간 => 뭔가를 찾으려면
			// 터미널에 있는 한줄로 쭉 이어진 큰 사물함 => 물건을 넣어놓았어요.
			// 동업자한테 사물함에 있는 물건을 몰래 빼가라고 해요
			// 뭐라고 연락해줄 건가요? => 사물함 번호를 이야기해 줌!
			//							몇번째 사물함인지?
			// 아무튼 사물함을 열 수 있다 = 최소한 정보를 줄 수 있음!
			// 사물함을 가리키는 순간부터 정보가 있다는 뜻이니까
			// "내가 사물함에 안 넣었어" 를 비밀스럽게 말하기 위해선
			// 몇 번째 사물함이라고 말해야 할까?
			// 0번째 사물함을 열어
			// 첫번째 사물함은 실존함 => 그보다 한 칸 앞?
			// 0번째 사물함만이 "없음" 나머지는 "있음"
			// 존재한다 => 1이라면? 2라면? 3이라면? 4라면? 1800경번 반복하셔야 합니다.
			// 존재하지 않는다면 => 0번째라면?
			// 존재하지 않지 않다 => not 0 => 존재한다
			// null => 존재하지 않음
			// not null => 존재함!

			// 두 개 가지고 해보죠!
			// 내가 두 명의 정찰대원을 보냈고 "공격해도 되나"를 물어봤음! 
			// True  = 숫자가 존재함 (1)
			// False = 0
			// A          B       Result
			// True       True  = True			 1 * 1 = 1
			// True       False = False			 1 * 0 = 0
			// False      True  = False			 0 * 1 = 0
			// False      False = False			 0 * 0 = 0
			//									 논리곱
			//									  And
			// 결과가 참이 되는 경우의 수 : A가 참 그리고 B도 참

			// A          B       Result
			// True       True  = True			1 + 1 = 2
			// True       False = True			1 + 0 = 1
			// False      True  = True			0 + 1 = 1
			// False      False = False			0 + 0 = 0
			//									논리합
			//									 Or
			// 결과가 참이 되는 경우의 수 : A가 참 또는 B가 참

			// A          B       Result
			// True       True  = False			1 - 1 =  0
			// True       False = True			1 - 0 =  1
			// False      True  = True			0 - 1 = -1
			// False      False = False			0 - 0 =  0
			//									배타적 논리합
			//									Exclusive
			//									 XOR
			// 결과가 참이 되는 경우의 수 : A가 참 아니면 B가 참
			// 글면.. 이건 왜 필요한 거지?
			// 둘 중 하나만 참일 때에 쓰는 경우는 뭐가 있을까요?
			// 방향키
			// 왼쪽 방향 오른쪽 방향 => 멈춘다.

			// 항상 정해진 방향 => 왼쪽이 많음
			// if(왼쪽) 왼쪽으로 간다
			// else(오른쪽) 오른쪽으로 간다

			// 오른쪽으로 갑니다 ㅎㅎ
			// if(왼쪽) 왼쪽으로 간다
			// if(오른쪽) 오른쪽으로 간다

			// 제자리걸음 ㅎㅎ
			// if(왼쪽)   방향 - 1
			// if(오른쪽) 방향 + 1
			// 방향으로 가기

			// 멈추게 ㅎㅎ
			// if(왼쪽)   방향 - 1
			// if(오른쪽) 방향 + 1
			// if(방향이있다면) 방향으로 가기

			// => 왼쪽이나 오른쪽 둘 중에 하나만 눌렀을 때 가도록!
			// 왼쪽과 오른쪽이 다르다! => 다른지 체크가 가능!

			// @ at

			// !  not (Bang / Exclamation Mark)
			// && and (Ampersand)
			// || or  (bar)
			// ^  xor (caret)

			// A =! B 
			// A = !B A는 not B
			// B가 True일 때 A = False
			// = 하나만 쓰는 경우 : 대입 연산자
			// A = True : A에다가 True 대입한다

			// A == B A와 B는 같다 (=이 두개 이상 들어간 상태라면 어떤 언어든지!)
			// A != B A와 B는 같지 않다 ≠   !   =
			//                equal not => not equal
			// A >  B  A는 B보다 크다
			// A >= B  A는 B보다 크거나 같다 ≥
			// A <  B  A는 B보다 작다
			// A <= B  A는 B보다 작거나 같다 ≤
		}
	}
}
