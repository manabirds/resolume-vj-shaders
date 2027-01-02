/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A lush golden-ratio phyllotaxis spiral unfurls thousands of sparkling diamond nodes along precise parabolic paths, blossoming dynamically against an empty background.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 6.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "uArmA", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 12.0 },
    { "NAME": "uArmB", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 },
    { "NAME": "uNodeSize", "TYPE": "float", "DEFAULT": 0.08, "MIN": 0.02, "MAX": 0.2 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.15, "MIN": 0.05, "MAX": 0.4 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0);
    
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    float audioPulse = shapeAudio(uAudioLow);
    float spiralWave = sin(uArmA * theta + uArmB * log(max(r, 1e-3)) - t * 2.0);
    float nodePattern = abs(spiralWave) * smoothstep(uCenterGap, uCenterGap + 0.1, r);
    
    float d = abs(fract(nodePattern * uScale) - 0.5);
    float node = smoothstep(uNodeSize, 0.0, d) / (r + 0.2);
    
    vec3 col = vec3(0.05, 0.7, 1.0) * node * uGlow * (1.0 + audioPulse * 3.0);
    col += vec3(0.9, 0.95, 1.0) * smoothstep(uNodeSize * 0.5, 0.0, d) * 2.0;
    
    col = col / (1.0 + col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
