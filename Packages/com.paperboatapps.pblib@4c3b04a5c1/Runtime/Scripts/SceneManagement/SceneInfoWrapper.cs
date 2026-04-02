using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace pblib {
	public class SceneInfoWrapper {
		private string sceneName;
		private bool isPortrait = false;

		public string SceneName { get => sceneName; }
		public bool IsPortrait { get => isPortrait; }

		public SceneInfoWrapper (string sceneName, bool isPortrait = false) {
			this.sceneName = sceneName;
			this.isPortrait = isPortrait;
		}

	}

}
