Shader "Shader Graphs/SnowDeform" {
	Properties {
		_BaseMap ("BaseMap", 2D) = "white" {}
		_Normal ("Normal", 2D) = "white" {}
		_TerrainPosition ("TerrainPosition", Vector) = (0,0,0,0)
		[NoScaleOffset] _TerrainHeightMap ("TerrainHeightMap", 2D) = "white" {}
		_TerrainHeight ("TerrainHeight", Float) = 600
		[NoScaleOffset] _TerrainSplat ("TerrainSplat", 2D) = "white" {}
		_Offset ("Offset", Float) = 0
		_SnowDepth ("SnowDepth", Float) = 0
		_HeightMap ("HeightMap", 2D) = "white" {}
		_HeightMapPosition ("HeightMapPosition", Vector) = (0,0,0,0)
		_HeightMapSize ("HeightMapSize", Float) = 20
		_Metalic ("Metalic", Float) = 0
		_Smoothness ("Smoothness", Float) = 0
		_AlphaClipping ("AlphaClipping", Float) = 0
		_TracksColor ("TracksColor", Vector) = (0.2725881,0.3134242,0.509804,1)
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