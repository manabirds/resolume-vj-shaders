/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Golden-ratio Fibonacci phyllotaxis spiral of glowing diamond nodes.", "CATEGORIES": ["PHYLLOTAX", "GEOMETRIC"], "CREDIT": "Expert VJ Shader Programmer", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "uArmA", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 12.0 }, { "NAME": "uArmB", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 10.0 }, { "NAME": "uNodeSize", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.01, "MAX": 0.1 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.1, "MAX": 0.8 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float t = mod(TIME * uSpeed * 0.785398, 6.2831853);
    float beat = shapeAudio(uAudioLow);
    
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    float spiralWave = sin(uArmA * theta + uArmB * log(max(r, 1e-3)) + t);
    float d = abs(spiralWave) / max(fwidth(spiralWave), 0.0001);
    float line = smoothstep(uNodeSize, 0.0, d);
    
    float centerMask = smoothstep(uCenterGap, uCenterGap + 0.2, r);
    
    vec3 col = vec3(0.0, 0.9, 1.0) * line * uGlow;
    col += vec3(0.7, 0.2, 1.0) * smoothstep(0.8, 0.0, r) * 0.5;
    col *= centerMask;
    
    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
