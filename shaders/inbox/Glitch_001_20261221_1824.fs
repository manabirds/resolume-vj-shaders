/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer4 / Main Visual] Dynamic RGB chromatic split waves and fast scrolling neon cyber data-streams.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 10.0, "MIN": 2.0, "MAX": 30.0 }, { "NAME": "uGlitchIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uAudioBass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

float hash12(vec2 p) {
    p = fract(p * vec2(5.39, 7.13));
    p += dot(p, p + 45.32);
    return fract(p.x * p.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    
    float slice = floor(uv.y * 20.0 + t * 5.0);
    float glitchOffset = (hash12(vec2(slice, t)) - 0.5) * 0.1 * uGlitchIntensity;
    
    vec2 uvR = uv + vec2(glitchOffset + 0.02, 0.0);
    vec2 uvG = uv + vec2(glitchOffset, 0.0);
    vec2 uvB = uv + vec2(glitchOffset - 0.02, 0.0);
    
    float pR = sin(uvR.x * uScale + t * 5.0) * cos(uvR.y * uScale);
    float pG = sin(uvG.x * uScale + t * 4.8) * cos(uvG.y * uScale);
    float pB = sin(uvB.x * uScale + t * 5.2) * cos(uvB.y * uScale);
    
    float audio = shapeAudio(uAudioBass);
    vec3 col = vec3(pR, pG, pB) * (1.0 + audio * 1.5);
    col = smoothstep(-0.2, 0.8, col);
    
    gl_FragColor = vec4(col, 1.0);
}
