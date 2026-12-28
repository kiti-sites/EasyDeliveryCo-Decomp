Shader "CTI/CTI URP SG Billboard" {
	Properties {
		_HueVariation ("Color Variation", Vector) = (0.9,0.5,0,0.1019608)
		[NoScaleOffset] _BaseMap ("Albedo (RGB) Alpha (A)", 2D) = "white" {}
		_Cutoff ("-    Alpha Cutoff", Range(0, 1)) = 0.5
		_AlphaLeak ("-    Alpha Leak Suppression", Range(0.5, 1)) = 0.6
		[NoScaleOffset] _BumpSpecMap ("Normal (AG) Translucency(R) Smoothness(B)", 2D) = "linearGrey" {}
		_BumpScale ("-    Normal Scale", Range(0, 4)) = 1
		_Smoothness ("-    Smoothness", Range(0, 1)) = 1
		_SpecColor ("Specular", Vector) = (0.2,0.2,0.2,0)
		_WindStrength ("Wind Strength", Float) = 1
		_Translucency ("Strength (X) Power (Y) Distortion (Z)", Vector) = (1,8,0.1,0)
		_BillboardScale ("Billboard Scale", Float) = 2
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