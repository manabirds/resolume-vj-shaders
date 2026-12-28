/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Interlocking golden armillary rings tilt in pseudo-3D perspective around an untouched central circular logo sanctuary.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.44, "MIN": 0.35, "MAX": 0.72 },
    { "NAME": "uAudioReact", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uExposure", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.6, "MAX": 1.4 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 }
  ]
}*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapedFft(float rawFft, float timeVal, float freqHz) { return clamp(max(rawFft, 0.22 + 0.14 * sin(timeVal * freqHz * 6.2831853)), 0.0, 1.0); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    
    float audioB = shapedFft(audioBass, TIME, 1.0) * uAudioReact;
    float audioM = shapedFft(audioMed, TIME, 2.0) * uAudioReact;
    float audioH = shapedFft(audioHigh, TIME, 4.0) * uAudioReact;
    
    vec3 col = vec3(0.0);
    
    for(int i = 1; i <= 4; i++) {
        float fi = float(i);
        float radius = 0.15 + fi * 0.12 + audioB * 0.03;
        float tilt = sin(t * 0.5 + fi) * 0.5;
        float angDist = abs(sin(theta * fi + t * (float(i) * 0.5 - 1.0) + tilt));
        float ring = smoothstep(0.015, 0.0, abs(r - radius)) * (0.5 + 0.5 * angDist);
        
        float ticks = step(0.85, abs(sin(theta * (20.0 + fi * 10.0)))) * smoothstep(0.02, 0.0, abs(r - radius));
        
        vec3 ringCol = vec3(1.0, 0.8, 0.4) * (ring + ticks * 1.5) * (0.8 + audioM * 0.5);
        col += ringCol;
    }
    
    float starNeedle = smoothstep(0.008, 0.0, abs(uv.x * sin(t + audioH) + uv.y * cos(t))) * step(r, 0.55) * step(0.1, r);
    col += vec3(0.6, 0.9, 1.0) * starNeedle * (2.0 + audioH * 3.0);
    
    // Center Safe Gap Protection
    float safeMask = smoothstep(uCenterGap - 0.05, uCenterGap + 0.02, r);
    col *= safeMask;
    
    col *= uExposure * uGlow;
    col = acesApprox(col);
    
    float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = clamp(lum * 1.5, 0.0, 1.0);
    
    gl_FragColor = vec4(col, alpha);
}
