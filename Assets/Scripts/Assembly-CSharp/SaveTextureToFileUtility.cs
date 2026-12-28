using System;
using System.IO;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Rendering;

public class SaveTextureToFileUtility : MonoBehaviour
{
	public enum SaveTextureFileFormat
	{
		EXR = 0,
		JPG = 1,
		PNG = 2,
		TGA = 3
	}

	public static void SaveTextureToFile(Texture source, string filePath, int width, int height, SaveTextureFileFormat fileFormat = SaveTextureFileFormat.PNG, int jpgQuality = 95, bool asynchronous = false, Action<bool> done = null)
	{
		if (!(source is Texture2D) && !(source is RenderTexture))
		{
			done?.Invoke(obj: false);
			return;
		}
		if (width < 0 || height < 0)
		{
			width = source.width;
			height = source.height;
		}
		RenderTexture resizeRT = RenderTexture.GetTemporary(width, height, 0);
		Graphics.Blit(source, resizeRT);
		NativeArray<byte> narray = new NativeArray<byte>(width * height * 4, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
		AsyncGPUReadbackRequest asyncGPUReadbackRequest = AsyncGPUReadback.RequestIntoNativeArray(ref narray, resizeRT, 0, (AsyncGPUReadbackRequest request) =>
		{
			if (!request.hasError)
			{
				NativeArray<byte> nativeArray = fileFormat switch
				{
					SaveTextureFileFormat.EXR => ImageConversion.EncodeNativeArrayToEXR(narray, resizeRT.graphicsFormat, (uint)width, (uint)height), 
					SaveTextureFileFormat.JPG => ImageConversion.EncodeNativeArrayToJPG(narray, resizeRT.graphicsFormat, (uint)width, (uint)height, 0u, jpgQuality), 
					SaveTextureFileFormat.TGA => ImageConversion.EncodeNativeArrayToTGA(narray, resizeRT.graphicsFormat, (uint)width, (uint)height), 
					_ => ImageConversion.EncodeNativeArrayToPNG(narray, resizeRT.graphicsFormat, (uint)width, (uint)height), 
				};
				File.WriteAllBytes(filePath, nativeArray.ToArray());
				nativeArray.Dispose();
			}
			narray.Dispose();
			done?.Invoke(!request.hasError);
		});
		if (!asynchronous)
		{
			asyncGPUReadbackRequest.WaitForCompletion();
		}
	}
}
