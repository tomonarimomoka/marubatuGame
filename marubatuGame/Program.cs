using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace marubatuGame
{
	class Program
	{

		//変えない変数
		public static readonly int X_SIZE = 3;
		public static readonly int Y_SIZE = 3;
		public static readonly String MARU = "○";
		public static readonly String BATU = "×";
		public static readonly String BLANK = "　";
		//変わる変数
		public static int now_PLAYER = -1;
		public static int PLAYER_HITO = 1;
		public static int PLAYER_KIKAI = 2;
		public static int countOfBatu = 0;
		public static int x = 0;
		public static int y = 0;
		public static String board[] = String[X_SIZE * Y_SIZE];
		public static String checkboard[] = new String[3];
		public static int humanBannti = -2;
		public static int aiBannti = -2;



		public static void main(String[] args)
		{
			//ルール説明
			System.out.println("まるばつげーむVer.7です。");

			//ボードに一度全てBLANKをいれる。
			board(board);

			//ルール説明
			ruleDescription();

			//人に先手か後手かえらばせる。
			int firstOrSecond = chooseFirstMove();


			boolean bingoFlag = false;
			int lastbannti = -1;

			//メインループ
			if (firstOrSecond == 1)
			{
				//機械が打つとき
				//メインループ
				while (!bingoFlag && checkTheVacant(board) == false)
				{
					//機械がうつ	
					//ばんちを更新
					aiBannti = game_AI(lastbannti);

					if (aiBannti == -100)
					{
						bingoFlag = true;
						displayWinOrLose(aiBannti);
					}
					//次回リーチを探すときのために記録しておく
					if (bingoFlag) { break; }
					lastbannti = aiBannti;
					//ヒトが打つ
					bingoFlag = game_HITO();
					if (bingoFlag) { break; }


				}

			}
			else
			{
				//メインループメインループ
				while (!bingoFlag && checkTheVacant(board) == false)
				{
					//ヒトが打つ
					bingoFlag = game_HITO();
					if (bingoFlag) { break; }
					//機械がうつ	
					aiBannti = game_AI(lastbannti);

					if (aiBannti == -100)
					{
						bingoFlag = true;
						displayWinOrLose(aiBannti);
					}

					if (bingoFlag) { break; }
					//次にリーチを探すときのために記録しておく
					lastbannti = aiBannti;


				}
			}
		}

		public static boolean game_HITO()
		{
			//ヒトが打つ
			now_PLAYER = PLAYER_HITO;
			humanBannti = -1;
			int[] boardBlank = whichTheBanntiIsCanOrCannot(board);
			while (checkTheBannti(boardBlank, humanBannti) != true)
			{
				humanBannti = inputBannti();
			}
			board[humanBannti] = MARU;

			//盤面表示
			showTheBoard(board);

			//連続か確認
			return bingoFlag(board, now_PLAYER, humanBannti);

		}

		//bingoFlag = falseのときのみlastbanntiを知れればよい。
		//なぜならばbingoFlag = trueのときはゲームが終わるので知る必要がない
		public static int game_AI(int lastbannti)
		{
			//機械が打つとき
			//リーチを探す
			//ひとつ前の番地をしらべて今からおく番地をきめる
			now_PLAYER = PLAYER_KIKAI;
			int reachNumber = checkTheReach(now_PLAYER, lastbannti);
			aiBannti = returnReachBannti(reachNumber);

			//盤面表示
			showTheBoard(board);

			//連続か確認
			if (!bingoFlag(board, now_PLAYER, aiBannti))
			{
				//今からおくばんちと同じものを別で記録しておく
				return aiBannti;
			}
			else { return -100; }

		}

		//ボードの用意
		public static void board(String board[])
		{
			for (int i = 0; i < 9; i++)
			{
				board[i] = BLANK;
			}
		}

		public static int returnReachBannti(int reachNumber)
		{
			if (board[4] == BLANK)
			{
				//4が空いていれば通って×を入れられる
				board = compurterBanntiIs4(BATU, board);
				//lastbannti = 4;
				aiBannti = 4;
			}
			else if (reachNumber != -1)
			{
				//機械がリーチに打つ
				board[reachNumber] = BATU;
				aiBannti = reachNumber;
			}
			else
			{
				//機械がランダムで打つ
				//test
				System.out.println("リーチが見つからない。ランダムでおくよ。");

				int[] boardBlankRandom = blankBoardRandom();
				int computerRondom = computerRondom(boardBlankRandom);
				board[computerRondom] = BATU;
				aiBannti = computerRondom;
			}
			return aiBannti;
		}

		//プレイヤーに見せるルール説明
		public static void ruleDescription()
		{
			System.out.println("--------------------");
			System.out.println("|" + "  0  " + "|" + "  1  " + "|" + "  2   " + "|");
			System.out.println("--------------------");
			System.out.println("|" + "  3  " + "|" + "  4  " + "|" + "   5  " + "|");
			System.out.println("-------------------");
			System.out.println("|" + "  6  " + "|" + "  7  " + "|" + "  8  " + "|");
			System.out.println("-------------------");
		}

		//今の盤面を表示する
		public static void showTheBoard(String board[])
		{
			//プレイヤーに見せる画面
			System.out.println(board[0] + "  " + "|" + "  " + board[1] + "  " + "|" + "  " + board[2]);
			System.out.println("--------------------");
			System.out.println(board[3] + "  " + "|" + "  " + board[4] + "  " + "|" + "  " + board[5]);
			System.out.println("--------------------");
			System.out.println(board[6] + "  " + "|" + "  " + board[7] + "  " + "|" + "  " + board[8]);
		}

		//先手、後手を選ばせる。
		public static int chooseFirstMove()
		{
			int whichIsFirstMove = -1;
			while (whichIsFirstMove != 0 || whichIsFirstMove != 1)
			{
				System.out.println("先手なら0を、後手なら1を入力してください");
				Scanner scanner = new Scanner(System.in);
				whichIsFirstMove = scanner.nextInt();
				if (whichIsFirstMove == 0 || whichIsFirstMove == 1) { break; }
			}
			return whichIsFirstMove;
		}

		//player交代
		public static int exchengNextPlayer(int now_PLAYER)
		{
			if (now_PLAYER == PLAYER_HITO)
			{
				System.out.println("次は機械が打ちます");
				return PLAYER_KIKAI;
			}
			else
			{
				System.out.println("あなたの番です");
				return PLAYER_HITO;
			}
		}


		//置けない場所にはー１と表示させる。おける場所には番号をおく。
		//イメージで-1.1,2,3,-1,5,6,-1,8
		public static int[] whichTheBanntiIsCanOrCannot(String[] board)
		{
			//初期値ー１をいれる。
			int[] boardBlank = { -1, -1, -1, -1, -1, -1, -1, -1, -1 };
			//int blankCount = 0;
			for (int i = 0; i < 9; i++)
			{
				//もし元のボードが空いていれば
				if (board[i] == BLANK)
				{
					//その空いている場所と同じ場所のボードブランクに数字を入れる
					boardBlank[i] = i;
					//ブランクカウントに１＋
				}
				else
				{
					boardBlank[i] = -1;
				}
			}

			return boardBlank;

		}

		//ヒトが打つ
		public static int inputBannti()
		{
			Scanner inputBannti = new Scanner(System.in);
			humanBannti = inputBannti.nextInt();
			return humanBannti;
		}

		public static boolean checkTheBannti(int[] boardBlank, int bannti)
		{
			//○×がおけるか（まだおいていない）かどうか判定）
			if (bannti < 0 || bannti > 8)
			{
				System.out.println("０から8までの整数を入力してください");
				return false;
			}
			else
			{
				if (boardBlank[bannti] == -1)
				{
					System.out.println("そこにはおけません");
					System.out.println("再度番号をを入力してください。");
					return false;
				}
				else
				{
					return true;
				}
			}
		}
		//機械がランダムで打つとき
		public static int[] blankBoardRandom()
		{
			int blankCount = 0;
			int[] boardBlank = new int[10];

			for (int i = 0; i < 9; i++)
			{
				//もし元のボードが空いていれば
				if (board[i] == BLANK)
				{
					//その空いている場所と同じ場所のボードブランクに数字を入れる
					boardBlank[blankCount + 1] = i;
					//ブランクカウントに１＋
					blankCount++;
				}
			}
			boardBlank[0] = blankCount;
			System.out.println(boardBlank[0] + "," + boardBlank[1] + "," + boardBlank[2] + "," + boardBlank[3] + "," + boardBlank[4] + "," + boardBlank[5] + "," + boardBlank[6] + "," + boardBlank[7] + "," + boardBlank[8] + "," + boardBlank[9]);
			return boardBlank;
		}

		public static int computerRondom(int[] boardBlankRandom)
		{
			//boardBlankRandomが０より多きい（＝空きがある）なら、ランダムにうつ。
			if (0 < boardBlankRandom[0])
			{
				Random random = new Random();
				int randomvalue = random.nextInt(boardBlankRandom[0]);
				int banntiComputer = boardBlankRandom[randomvalue];
				return banntiComputer;
				//boardBlankRandomが０（＝空きがない）なら、-1を返す
			}
			else
			{
				return -1;
			}

		}

		//4に打つ
		public static String[] compurterBanntiIs4(String BATU, String board[])
		{
			if (board[4] == BLANK)
			{
				//番地４に×をいれる。
				board[4] = BATU;
			}
			return board;
		}


		//banntiを変換
		//番地のX座標、Y座標を決定する。
		public static int coordinateX(int bannti)
		{
			switch (bannti)
			{
				case -1:
					return -1;
				case 0:
					return 0;
				case 1:
					return 1;
				case 2:
					return 2;
				case 3:
					return 0;
				case 4:
					return 1;
				case 5:
					return 2;
				case 6:
					return 0;
				case 7:
					return 1;
				case 8:
					return 2;
				default:
					return -1;
			}
		}

		public static int coordinateY(int bannti)
		{
			switch (bannti)
			{
				case -1:
					return -1;
				case 0:
					return 0;
				case 1:
					return 0;
				case 2:
					return 0;
				case 3:
					return 1;
				case 4:
					return 1;
				case 5:
					return 1;
				case 6:
					return 2;
				case 7:
					return 2;
				case 8:
					return 2;
				default:
					return -1;
			}
		}
		//x,yからばんちを吐き出す
		public static int coordinateBannti(int x, int y)
		{
			int bannti = x + (y * Y_SIZE);
			return bannti;
		}
		//BINGOcheck
		//勝敗判定
		//勝敗判定はある一つの番地から見て調べるので、何度もcountが変わることはない。
		//つまり何度もcount=1にする櫃余はない。
		public static boolean bingoFlag(String board[], int now_PLAYER, int bannti)
		{
			String kigou = "△";
			if (now_PLAYER == PLAYER_HITO)
			{
				kigou = MARU;
			}
			else
			{
				kigou = BATU;
			}
			int count = 0;
			//x,yにわける
			int x = coordinateX(bannti);
			int y = coordinateY(bannti);
			//人、機械ともに初めは継続する
			if (bannti == -2 || x == -1 || y == -1)
			{
				count = 1;
			}

			while (count < 3)
			{
				//(x+1,y)
				count = 0;
				for (int i = 0; i <= 2; i++)
				{
					//x,yからばんちを吐き出す
					int checkbannti = coordinateBannti(i, y);
					if (board[checkbannti] == kigou)
					{
						count++;
					}
				}
				if (count == 3) { break; }

				//(x,y+1)
				count = 0;
				for (int i = 0; i <= 2; i++)
				{
					//x,yからばんちを吐き出す
					int checkbannti = coordinateBannti(x, i);
					if (board[checkbannti] == kigou)
					{
						count++;
					}
				}
				if (count == 3) { break; }

				//048
				count = 0;
				for (int i = 0; i <= 8; i += 4)
				{
					if (board[i] == kigou)
					{
						count++;
					}
				}
				if (count == 3) { break; }
				//246
				count = 0;
				for (int i = 2; i <= 6; i += 2)
				{
					if (board[i] == kigou)
					{
						count++;
					}
				}
				if (count == 3) { break; }
				break;

			}
			return displayWinOrLose(count);
		}

		//面倒なのでcount=3なら勝ちか負けを表示するかんすうを作る。
		public static boolean displayWinOrLose(int count)
		{
			if (count == 3)
			{
				if (now_PLAYER == PLAYER_HITO)
				{
					System.out.println("あなたの勝ちです");
				}
				else
				{
					System.out.println("あなたの負けです。");
				}
				return true;
			}
			else
			{
				if (checkTheVacant(board))
				{
					System.out.println("引き分けです");
					return true;
				}
				else { return false; }
			}

		}


		//リーチを探すときに使う。checkboardをしらべてreachbanntiを返す。
		public static int returnreach(int countOfBatu, String checkboard[], int x, int y, int xORy)
		{
			int reachbannti = -1;
			if (countOfBatu != 2) return -1;
			for (int i = 0; i <= 2; i++)
			{
				if (checkboard[i] == BLANK)
				{
					//ｘがかわる
					if (xORy == 0)
					{
						reachbannti = coordinateBannti(i, y);
						if (board[reachbannti] == BLANK)
						{
							return reachbannti;
						}

						//ｙがかわる
					}
					else if (xORy == 1)
					{
						reachbannti = coordinateBannti(x, i);
						if (board[reachbannti] == BLANK)
						{
							return reachbannti;
						}
					}
				}
			}
			return reachbannti;
		}

		//次におこうとしている番地がBLANKかどうかを判定し、置けるならreachbanntiをかえし,おけないなら-1を返す。
		public static int returnreach(int patarn)
		{
			if (countOfBatu == 2)
			{
				for (int i = 0; i <= 8; i += patarn)
				{
					if (board[i] == BLANK)
					{
						//reachbannti = i;
						return i;
					}
				}
				return -1;
			}
			else
			{
				return -1;
			}
		}

		//今のプレイヤーが次に置いたらビンゴになるような場所を探しあてる
		//つまりひとつ前の自分がおいたばんちを調べる。
		//reachがかかっていいたらビンゴになる場所、なければー１を返す。
		public static int checkTheReach(int now_PLAYER, int lastbannti)
		{

			if (lastbannti == -1) { return -1; }
			//ひとつ前の×のXとYを決める。
			x = coordinateX(lastbannti);
			y = coordinateY(lastbannti);
			//(x+1,y)
			countOfBatu = 0;
			int reachbannti = -1;
			for (int i = 0; i <= 2; i++)
			{
				//x,yからばんちを吐き出す
				lastbannti = coordinateBannti(i, y);
				if (board[lastbannti] == BATU)
				{
					countOfBatu++;
					checkboard[i] = BATU;
				}
				else if (board[lastbannti] == MARU)
				{
					checkboard[i] = MARU;
				}
				else
				{
					checkboard[i] = BLANK;
				}
			}
			reachbannti = returnreach(countOfBatu, checkboard, x, y, 0);
			if (reachbannti != -1) { return reachbannti; }

			//(x,y+1)
			reachbannti = -1;
			countOfBatu = 0;
			for (int i = 0; i <= 2; i++)
			{
				//x,yからばんちを吐き出す
				lastbannti = coordinateBannti(x, i);
				if (board[lastbannti] == BATU)
				{
					countOfBatu++;
					checkboard[i] = BATU;
				}
				else if (board[lastbannti] == MARU)
				{
					checkboard[i] = MARU;
				}
				else
				{
					checkboard[i] = BLANK;
				}
			}
			reachbannti = returnreach(countOfBatu, checkboard, x, y, 1);
			if (reachbannti != -1) { return reachbannti; }

			//048
			reachbannti = -1;
			countOfBatu = 0;
			for (int i = 0; i <= 8; i += 4)
			{
				if (board[i] == BATU)
				{
					countOfBatu++;
				}
			}
			reachbannti = returnreach(4);
			if (reachbannti != -1) { return reachbannti; }

			//246
			reachbannti = -1;
			countOfBatu = 0;
			for (int i = 2; i <= 6; i += 2)
			{
				if (board[i] == BATU)
				{
					countOfBatu++;
				}
			}
			reachbannti = returnreach(2);
			if (reachbannti != -1) { return reachbannti; }
			//実際には通らない
			return -1;
		}



		//空いている枡があるかどうかを調べる
		public static boolean checkTheVacant(String board[])
		{
			//count=枡が埋まっている数
			int count = 0;
			for (int i = 0; i <= 8; i++)
			{
				if (board[i] == BLANK)
				{
					return false;
				}
				else
				{
					count++;
				}
			}

			if (count == 8)
			{
				return true;
			}
			else
			{
				return false;
			}
		}
	}
}