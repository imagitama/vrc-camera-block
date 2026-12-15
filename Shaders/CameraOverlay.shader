Shader "Custom/CameraBlock/CameraOverlay"
{
    SubShader
    {
        Tags { "Queue"="Overlay+100" "RenderType"="Opaque" "IgnoreProjector"="True" }
        Cull Front
        ZWrite Off
        ZTest Always
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #include "UnityCG.cginc"

            float _VRChatCameraMode;

            struct appdata { float4 vertex : POSITION; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct v2f { float4 pos : SV_POSITION; UNITY_VERTEX_OUTPUT_STEREO };

            v2f vert (appdata v)
            {
                v2f o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_OUTPUT(v2f, o);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.pos = UnityObjectToClipPos(v.vertex);
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                if (_VRChatCameraMode < 0.5) discard; // normal view and mirrors => invisible
                return fixed4(0,0,0,1);
            }
            ENDCG
        }
    }
}