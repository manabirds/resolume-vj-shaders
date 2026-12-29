/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Symmetrical vertical architectural LED light tubes with center logo gap.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uTubeCount", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 24.0 }, { "NAME": "uSegLen", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.1, "MAX": 1.0 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.35, "MAX": 0.8 }, { "NAME": "uDirection", "TYPE": "float", "DEFAULT": 1.0, "MIN": -1.0, "MAX": 1.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float tLoop = mod(TIME * uSpeed, 8.0) / 8.0;
    float phase = tLoop * 6.2831853 * uDirection;
    float tubeX = abs(uv.x) * max(uTubeCount, 4.0);
    float tubeId = floor(tubeX);
    float tubeFrac = fract(tubeX) - 0.5;
    float safeMask = step(uCenterGap, abs(uv.y)) * step(0.15, abs(uv.x));
    float seg = sin(uv.y * 10.0 * uSegLen + phase + tubeId);
    float fw = max(fwidth(tubeFrac), 1e-4);
    float tubeMask = smoothstep(0.15, 0.0, abs(tubeFrac) / fw) * smoothstep(0.2, 0.0, abs(seg));
    float audioLow = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    vec3 col = vec3(0.8, 0.95, 1.0) * tubeMask * uGlow;
    col += vec3(0.0, 0.7, 1.0) * tubeMask * (1.0 + audioLow * 2.0);
    col *= safeMask;
    col = (1.0 - exp(-col * 1.3));
    float luma = max(col.r, max(col.g, col.b));
    luma = smoothstep(0.02, 0.08, luma);
    col *= luma;
    float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
