/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Art Deco Architectural Line Art Overlay", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.35, "MAX": 0.8 }, { "NAME": "uStepCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 }, { "NAME": "uRayCount", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }, { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    if (r < uCenterGap) { gl_FragColor = vec4(0.0); return; }
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float pat = abs(uv.x) * uScale + sin(uv.y * uStepCount + t);
    vec3 col = vec3(0.9, 0.9, 1.0) * smoothstep(0.1, 0.0, abs(fract(pat) - 0.5)) * uGlow;
    col = smoothstep(0.02, 0.08, col);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
