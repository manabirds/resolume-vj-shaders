/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Precision geometric optical iris shutter framing a clean center safe zone.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uBlades", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0 }, { "NAME": "uOpenAmount", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.35, "MAX": 0.9 }, { "NAME": "uTickDensity", "TYPE": "float", "DEFAULT": 24.0, "MIN": 8.0, "MAX": 48.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    float openVal = max(uOpenAmount + shapeAudio(uAudioLow) * 0.1, 0.35);
    float bladeAngle = mod(theta, 6.28318 / uBlades);
    float bladeEdge = abs(bladeAngle - 0.5 * 6.28318 / uBlades);
    float iris = smoothstep(openVal - 0.05, openVal, r);
    float outline = 0.005 / (abs(r - openVal) + 0.001);
    vec3 col = vec3(0.0, 0.8, 1.0) * outline * uGlow;
    col += vec3(1.0, 1.0, 1.0) * smoothstep(0.48, 0.5, r) * 0.5;
    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
