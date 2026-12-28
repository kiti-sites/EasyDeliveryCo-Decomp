Shader "Shader Graphs/Fire" {
	Properties {
		[NoScaleOffset] _Gradient ("Gradient", 2D) = "white" {}
		[NoScaleOffset] _Noise01 ("Noise01", 2D) = "white" {}
		[NoScaleOffset] _Noise02 ("Noise02", 2D) = "white" {}
		[NoScaleOffset] _Mask01 ("Mask01", 2D) = "white" {}
		[NoScaleOffset] _Mask02 ("Mask02", 2D) = "white" {}
		_Noise01Tiling ("Noise01Tiling", Vector) = (1.2,1.2,0.28,-1.8)
		_Noise02Tiling ("Noise02Tiling", Vector) = (1,1,-0.08,-0.8)
		_DistortionIntensity ("DistortionIntensity", Float) = 0.2
		_BloomIntensity ("BloomIntensity", Float) = 3
		_OpacityDistortionIntensity ("OpacityDistortionIntensity", Float) = 0.05
		_SmoothStepIn ("SmoothStepIn", Float) = 0
		_SmoothStepOut ("SmoothStepOut", Float) = 1
		_DepthFade ("DepthFade", Float) = 0
		[HideInInspector] _QueueOffset ("_QueueOffset", Float) = 0
		[HideInInspector] _QueueControl ("_QueueControl", Float) = -1
		[HideInInspector] [NoScaleOffset] unity_Lightmaps ("unity_Lightmaps", 2DArray) = "" {}
		[HideInInspector] [NoScaleOffset] unity_LightmapsInd ("unity_LightmapsInd", 2DArray) = "" {}
		[HideInInspector] [NoScaleOffset] unity_ShadowMasks ("unity_ShadowMasks", 2DArray) = "" {}
	}
	//DummyShaderTextExporter
	SubShader{
		Tags { "RenderType" = "Opaque" }
		LOD 200

		Pass
		{
			HLSLPROGRAM
			#pragma vertex vert
			#pragma fragment frag

			float4x4 unity_ObjectToWorld;
			float4x4 unity_MatrixVP;

			struct Vertex_Stage_Input
			{
				float4 pos : POSITION;
			};

			struct Vertex_Stage_Output
			{
				float4 pos : SV_POSITION;
			};

			Vertex_Stage_Output vert(Vertex_Stage_Input input)
			{
				Vertex_Stage_Output output;
				output.pos = mul(unity_MatrixVP, mul(unity_ObjectToWorld, input.pos));
				return output;
			}

			float4 frag(Vertex_Stage_Output input) : SV_TARGET
			{
				return float4(1.0, 1.0, 1.0, 1.0); // RGBA
			}

			ENDHLSL
		}
	}
	Fallback "Hidden/Shader Graph/FallbackError"
	//CustomEditor "UnityEditor.ShaderGraph.GenericShaderGraphMaterialGUI"
}