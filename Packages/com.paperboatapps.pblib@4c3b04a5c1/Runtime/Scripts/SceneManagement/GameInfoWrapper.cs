using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace pblib {
	public enum AllGameType {
		cocos2dx,
		swift,
		unity
	};

	[CreateAssetMenu(fileName = "GameInfo", menuName = "ScriptableObjects/GameInfoObject", order = 1)]
	public class GameInfoWrapper : ScriptableObject {
		private AllGameType gameType;

		private string gameName;
		private string odrTagName;
		private string folderName;
		private bool isPortrait = false;
		private bool isApplet = false;
		private bool isDownloadable = false;
		private bool gameLaunched = false;

		public AllGameType GameType { get => gameType; }
		public string GameName { get => gameName; }
		public string ODRTag { get => odrTagName; }
		public string FolderName { get => folderName; }
		public bool IsApplet { get => isApplet; }
		public bool IsDownloadable { get => isDownloadable; }
		public bool IsPortrait { get => isPortrait; }
		public bool GameLaunched { get => gameLaunched; set => gameLaunched = value; }

		public void Set (AllGameType gameType, string gameName, bool isPortrait, string odrTag = "", bool isApplet = false, bool isDownloadable = false, string folderName = "") {
			this.gameType = gameType;
			this.gameName = gameName;
			this.odrTagName = odrTag;
			this.isPortrait = isPortrait;
			this.isApplet = isApplet;
			this.isDownloadable = isDownloadable;
			this.folderName = folderName;
			gameLaunched = false;
		}

	}

}
