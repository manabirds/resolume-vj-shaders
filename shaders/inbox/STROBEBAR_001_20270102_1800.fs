/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] An architectural array of high-intensity stage blinder strobe bars fires blinding white and amber beams in sync with rapid rhythms.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 10.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.1, "MIN": 0.02, "MAX": 0.3 }, { "NAME": "uBarAngle", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uDotDensity", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 32.0 }, { "NAME": "uStrobeDuty", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 0.45 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv.x = abs(uv.x);
    float barId = floor((uv.y + 0.5) * uScale);
    float dotX = fract(uv.x * uDotDensity + TIME * uSpeed);
    float strobe = step(dotX, uStrobeDuty) * (0.5 + 0.5 * sin(TIME * 10.0 + barId));
    float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5) * 2.0;
    float luma = smoothstep(0.4, 0.0, abs(fract((uv.y + 0.5) * uScale) - 0.5)) * strobe * (1.0 + audioBoost);
    vec3 col = vec3(1.0, 0.9, 0.7) * luma + vec3(0.0, 0.6, 1.0) * luma * 0.5;
    col = col / (1.0 + col);
    col = smoothstep(0.02, 0.08, col);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
