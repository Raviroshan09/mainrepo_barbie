using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace pblib
{
	[CreateAssetMenu(fileName = "BundleInfo", menuName = "BundleInfo/Create")]
	public class BundleInfo : ScriptableObject
	{
		[SerializeField] private BundleType bundleType;
		public BundleType Type
		{
			get => bundleType;
			set => bundleType = value;
		}
		[SerializeField] private string bundleName;
		public string Name
		{
			get => bundleName;
			set => bundleName = value;
		}

		[SerializeField] private string version;
		public string Version
		{
			get => version;
			set => version = value;
		}
		[SerializeField] private string odrTag;
		public string ODRTag
		{
			get => odrTag;
			set => odrTag = value;
		}

		[SerializeField] private string padTag;
		public string PADTag
		{
			get => padTag;
			set => padTag = value;
		}

		[SerializeField] private string streamingAssetsSubFolder;
		public string StreamingAssetsSubFolder
		{
			get => streamingAssetsSubFolder;
			set => streamingAssetsSubFolder = value;
		}

		public enum BundleType
		{
			Bundled,
			ODR,
			PAD,
			CDN
		}
	}
}
