/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] 45-degree isometric acoustic wave mesh",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 20.0 },
    { "NAME": "uAmplitude", "TYPE": "float", "DEFAULT": 0.14, "MIN": 0.02, "MAX": 0.35 },
    { "NAME": "uNodeSize", "TYPE": "float", "DEFAULT": 0.025, "MIN": 0.005, "MAX": 0.06 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float audio = shapeAudio(uAudioMid);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    
    vec2 isoUV = vec2(uv.x - uv.y, uv.x + uv.y) * 0.70710678;
    vec2 gridUV = isoUV * uScale;
    
    float wave = 0.0;
    for (int i = 0; i < 12; i++) {
        float fi = float(i);
        vec2 dir = vec2(cos(fi * 0.523598), sin(fi * 0.523598));
        wave += sin(dot(gridUV, dir) + t + fi) * (uAmplitude + audio * 0.1);
    }
    
    vec2 st = fract(gridUV) - 0.5;
    float gridLines = min(abs(st.x), abs(st.y));
    float lineMask = smoothstep(0.05, 0.01, gridLines);
    
    float nodeDist = length(st);
    float nodeMask = smoothstep(uNodeSize, 0.0, nodeDist);
    
    vec3 cyan = vec3(0.0, 0.9, 1.0);
    vec3 ice = vec3(0.7, 0.9, 1.0);
    
    vec3 col = cyan * lineMask * abs(wave) + ice * nodeMask * 2.0;
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
