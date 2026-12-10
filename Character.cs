using System;
using System.Collections.Generic;
using System.Text;

namespace CSPractice
{
	//이름 쓰는 법! 표기법!
	//프로그래밍에서 띄어쓰기란 존재하지 않는다!
	//띄어 쓰면 다른 걸로 구분을 해야 해요!
	//하나의 뜻은 띄어쓰기없이 표기하기!
	//Space 대신 Shift를 사용해서 띄어쓰기를 한다!
	//대문자가 나오면 띄어쓰기가 된 거구나!

	//damagePerSeconds   : 카멜표기법 = 첫 글자가 소문자 띄어쓰기마다 대문자
	//					   C#, Unity : 변수 (숫자, 글자, 저장된 것들)

	//DamagePerSeconds   : 파스칼표기법 = 첫 글자가 대문자!
	//					   C#, Unity   : 변수말고 나머지 싹 다!
	//					   Unreal : 변수에도 씁니다!

	//damage_per_seconds : 스네이크표기법 = 띄어쓰기를 언더바(_)로 쓴다!

	//bIsValid : 헝가리안 표기법 = 맨 앞에 어떤 형태인지 이니셜을 써줌!
	//					   Unreal : 맨 앞에 b가 들어가는 경우! => 부울 자료형!

	//Coding Standard : 코딩 표준 => 주류가 되는 사람의 맘대로!
	//머리
	//{
	//	내용
	//}

	//머리 {
	//	내용
	//}

	//머리 내용; << 이렇게 쓰면 딱 한줄만 가능!

	//HP와 데미지 => 숫자
	//정수와 실수를 나눠야 하는 이유
	//컴퓨터가 숫자를 저장하는 방법!
	//0000 0
	//0001 1    
	//0010 2    0.100 1/2 소수점을 고정해놓았어요!
	//0011 3	0.110 3/4
	//0100 4    0.010 1/4
	//1000 8    0.001 1/8  
	//실수는 어떻게 하죠?
	//Int 32개의 0과 1
	//-2147383648 ~ 2147483647
	//정수는 이 안에 개수가 딱 정해져있죠?
	//범위를 저장함
	//실수는 0 ~ 1 사이에 몇 개 있죠? 무한대 => 컴퓨터에 무한한 메모리
	//자리수, 점의 위치를 저장하기

	//하나의 bit (0 / 1)
	//byte = 8 bit 
	//정수
	//byte  = 1 byte = 8  bit = 256		(0 ~ 255)	스타 업그레이드!
	//short = 2 byte = 16 bit = 65536		(0 ~ 65535) 스타 데미지
	//int   = 4 byte = 32 bit = (43억) -21억 ~ 21억
	//							4,294,967,296 byte
	//							1kb = 1024b
	//							4,194,304kb
	//							1gb = 1024mb
	//							4gb
	//long  = 8 byte = 64 bit = (1800경) -9,223,372,036,854,775,808 ~ 9,223,372,036,854,775,807
	//실수 real       뜰 부
	//floating Point : 부동 소수점 
	//float = 4byte = 6 ~ 7자리 정밀도 : 단정밀도
	//				  1234567           123.4567  123456.7  0.0000001234567  1234567000.0
	//double = 8byte = 16자리 정밀도 : 배정밀도

	// 고양이 Cat
	// 육구말랑 Cat.softness
	//	나비	  navy

	// 예약어 => 예약? => 미리 약속 => 프로그래밍 언어에서 문법과 상관없이 쓰겠다고
	//								 선점해놓은 것! 예약석! => 이름으로 쓸 수 없음!
	// namespace, class, int, float, public, protected 같은 거!
	// 색이 파람 / 연분홍으로 된 애들!
	// 소문자로 들어감!
	// 기억해놓기!

	//classify
	//분류라고 하는 것!
	//대분류 소분류 => 분류는 더 나눠질 수 있음!
	//캐릭터를 더 세부 분류를 나눠볼 수 있을까?
	//기능 단위!
	public class Character
	{
		public int hitPoint;
		public int damage = 1;

		public bool isDead = false;
		public bool isRooted = false;

		//기능도 마찬가지로 남한테 보여주면 안되는 게 많아요!
		//캐릭터가 가진 기능중에 남이 맘대로 쓰도록 하면 안되는 함수!
		//죽음()

		//캐릭터를 만들기 위한 함수!
		//캐릭터()
		public Character()
		{
			
		}
		//캐릭터(hp,damage) << 매개변수
		public Character(int wantHP, int wantDamage)
		{
			//This Character
			//이 캐릭터의 생명력
			this.hitPoint	= wantHP;
			this.damage		= wantDamage;
		} 

		//스테이터스를 보여주는 기능
		//ShowStatus()
		//함수에서 매개변수는 없어도 괜찮거든요?
		//f() << 이거 됨!
		//결과물을 명시 => 스타크래프트 => 배럭 => 마린 생산 => 마린(유닛)
		//                엔지니어링베이 => 방어력 => 방어력(업글)
		//주는 게 있다면 (입력, Input) => 매개변수(Parameter) => 변인
		//받는 게 있어야지! (출력, Output) => 결과값(result) => return
		//리턴값! => 스텟 보여줘 => 어떤 리턴을 기대하시나요?
		//사업 망함 => 반환값이 없을 때 => 슬픔.....ㅜㅜ => 공허함
		//스타크래프트 : Legacy of the void (공허의 유산)

		//입력 => 행동 => 반환
		// X       O       X  필수여부
		// ()			 void
		//변수의 자료형 쓰는 것처럼 함수도 자료형을 쓰는 거예요!
		//변수에서도 기대한 결과값! 생명력 => int
		//						  공격() => int (얼마나 세게 때렸는가?)
		public void ShowStatus()
		{
			Console.WriteLine("==========<Status>==========");
			Console.WriteLine($"생명력 : {hitPoint}");
			Console.WriteLine($"데미지 : {damage}");
			Console.WriteLine("============================");
		}

		//선언
		//자료형 이름;
		//정의
		//자료형 이름 = 초기값;

		//int   = 32개의 0과 1로
		//float = 32개의 0과 1로
		//메모리에서 둘 중 하나를 마주쳤다! => 메모리만 봐서는 알 수 있는 방법이 없어요!
		//어떻게 읽어줬으면 좋겠어! 명시하는 과정!

		//롤 하는 중에 다른 사람의 정보를 어디까지 얻을 수 있는가?
		//스탯, 상태이상, 생명력, 마나, 레벨, 경험치
		//남은 궁극기 쿨타임? => 왜 안보여요? => 전략을 위해 감춰야 함!
		//각자 상대방의 팀 채팅, 핑
		//프로그램을 만든다고 한다면 "누구에게 보여줘야 하는가?"라고 하는 건 정보 자산!
		//아무런 설정을 하지 않으면 => 안보여요!

		//누구든지 볼 수 있도록! => 사회에 공헌한다 => 공공재 => 퍼블릭
		//public

		//나만 볼 수 있도록! => 프라이버시 => 프라이빗한 공간
		//아무것도 안 써도 자동으로 이것으로 적용됩니다!
		//private


	}


	//전사 : 캐릭터
	//메이플스토리 => 모험가
	//				 도적, 궁수, 전사, 마법사, 해적
	//전직을 하고 나서 모험가 스킬을 못쓰던가요? => 쓸 수 있긴 함!
	//아무런 문제 없이 원래 기능을 다 쓸 수 있습니다!
	//스테이터스도 그대로 모두 쓸 수 있을 거예요!
	public class ManaCharacter : Character
	{
		float mana;
	}

	public class Ahri : ManaCharacter
	{

	}


	//기력캐 : 캐릭터
	public class EnergyCharacter : Character
	{
		float energy;
	}

	public class Akali : EnergyCharacter
	{

	}


	public class Angel : ManaCharacter
	{

	}
	public class Devil : EnergyCharacter
	{

	}
	public class Human : Character
	{

	}
}
