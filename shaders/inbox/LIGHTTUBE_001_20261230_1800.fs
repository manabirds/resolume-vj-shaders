/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A symmetrical wall of vertical architectural LED light tubes pulses with cascading brightness while framing an empty central logo gap.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uTubeCount", "TYPE": "float", "DEFAULT": 12.0, "MIN": 6.0, "MAX": 24.0 }, { "NAME": "uSegLen", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.1, "MAX": 0.8 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.3, "MAX": 0.6 }, { "NAME": "uDirection", "TYPE": "bool", "DEFAULT": true }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 6.2831853);
    float audio = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);

    float cols = floor(uTubeCount + 0.5);
    float cellX = (uv.x + 0.5) * cols;
    float id = floor(cellX);
    float gvX = fract(cellX) - 0.5;

    float dir = uDirection ? 1.0 : -1.0;
    float yOffset = t * dir + id * 0.5;
    float seg = abs(fract(uv.y * uScale + yOffset) - 0.5);

    float tube = smoothstep(0.08, 0.02, abs(gvX));
    float luma = tube * smoothstep(uSegLen, 0.0, seg);
    
    if (abs(uv.x) < uCenterGap) luma *= 0.0;

    luma *= (1.0 + audio * 1.5);
    vec3 col = luma * mix(vec3(0.1, 0.7, 1.0), vec3(0.9, 0.2, 1.0), sin(id + t) * 0.5 + 0.5);
    col *= uGlow;
    col = col / (1.0 + col);

    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}
