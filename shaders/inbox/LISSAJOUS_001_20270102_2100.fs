/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Complex parametric Lissajous curves trace looping orbital patterns in mid-air, leaving glowing multi-phase afterglow trails that slowly dissolve into the void.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uFreqA", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 7.0 },
    { "NAME": "uFreqB", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.008, "MIN": 0.002, "MAX": 0.025 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0);
    
    float minDist = 10.0;
    for (int i = 0; i < 32; i++) {
        float phi = float(i) * (6.2831853 / 32.0);
        float curveT = t + phi * 0.1;
        vec2 pt = vec2(sin(uFreqA * curveT + t), sin(uFreqB * curveT)) * 0.45;
        float d = length(uv - pt);
        minDist = min(minDist, d);
    }
    
    float audioBoost = 1.0 + shapeAudio(uAudioMid) * 2.0;
    float trail = uGlow / max(minDist, 1e-4) * audioBoost;
    
    vec3 col = vec3(0.1, 0.9, 0.8) * trail;
    col += vec3(0.9, 1.0, 1.0) * smoothstep(0.02, 0.0, minDist) * 2.0;
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
