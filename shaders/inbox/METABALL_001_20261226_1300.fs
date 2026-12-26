/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "Glossy liquid-chrome metaballs merge and separate organically, reflecting a virtual environment with sharp neon rim highlights.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uBlobCount", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 10.0 },
    { "NAME": "uSmoothness", "TYPE": "float", "DEFAULT": 0.14, "MIN": 0.05, "MAX": 0.35 },
    { "NAME": "uChromeContrast", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    
    float t = mod(TIME * uSpeed * 0.5, 8.0) * 0.78539816;
    vec2 tCircle = vec2(cos(t), sin(t));
    
    float bass = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    float field = 0.0;
    int activeBlobs = int(uBlobCount + 0.5);
    
    for (int i = 0; i < 10; i++) {
        if (i >= activeBlobs) continue;
        float fi = float(i);
        vec2 blobPos = vec2(
            sin(t * (0.5 + fi * 0.2) + fi * 1.5) * 0.4,
            cos(t * (0.4 - fi * 0.15) + fi * 2.1) * 0.3
        );
        float d = length(uv - blobPos);
        field += (0.1 + bass * 0.05) / (d * d + 0.05);
    }
    
    float metaball = smoothstep(1.0 - uSmoothness, 1.0 + uSmoothness, field);
    
    vec3 chromeColor = vec3(0.1, 0.15, 0.25) + vec3(0.7, 0.8, 0.9) * metaball;
    vec3 neonRim = vec3(0.0, 0.8, 1.0) * pow(1.0 - metaball, 3.0) * uChromeContrast;
    
    vec3 col = chromeColor + neonRim;
    
    gl_FragColor = vec4(col, 1.0);
}
