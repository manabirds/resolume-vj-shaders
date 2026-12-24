/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Symmetrical wall of vertical architectural LED light tubes.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 2.0 }, { "NAME": "uTubeCount", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 24.0 }, { "NAME": "uSegLen", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.1, "MAX": 1.5 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.35, "MAX": 0.8 }, { "NAME": "uDirection", "TYPE": "float", "DEFAULT": 1.0, "MIN": -1.0, "MAX": 1.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    vec2 tCircle = vec2(cos(t), sin(t));
    
    vec3 col = vec3(0.0);
    if (abs(uv.y) > uCenterGap) {
        float xGrid = (uv.x + 0.5) * uTubeCount;
        float tubeFrac = fract(xGrid);
        float audioMod = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
        
        if (tubeFrac < 0.25) {
            float ySlide = uv.y + tCircle.x * uDirection * 0.5;
            float seg = abs(fract(ySlide / uSegLen) - 0.5) / max(fwidth(ySlide), 1e-4);
            float line = 1.0 - smoothstep(0.0, 2.0, seg);
            col = vec3(0.8, 0.9, 1.0) * line * uGlow * (1.0 + audioMod);
        }
    }
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= 1.0 - smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
