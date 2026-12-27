/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Stacked symmetrical V-shaped laser chevrons drive laterally outward or inward along both flanks, leaving a clean pitch-black central corridor for logo projection. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 6.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uSlope", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.5 }, { "NAME": "uSpacing", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.2, "MAX": 0.7 }, { "NAME": "uDirection", "TYPE": "float", "DEFAULT": 1.0, "MIN": -1.0, "MAX": 1.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    if (abs(uv.x) < uCenterGap) {
        gl_FragColor = vec4(0.0);
        return;
    }
    float t = mod(TIME * uSpeed * 0.5 * uDirection, 8.0);
    vec2 foldedUV = vec2(abs(uv.x), uv.y);
    float d = abs(foldedUV.y - (foldedUV.x - uCenterGap) * uSlope);
    float wave = fract(d * uScale - t);
    float edge = abs(wave - 0.5);
    float aa = max(fwidth(d * uScale), 0.0001);
    float wire = 1.0 - smoothstep(0.0, 0.08 + aa, edge);
    float audioMod = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    vec3 col = vec3(0.0, 0.8, 1.0) * wire * uGlow * (1.0 + audioMod * 2.0);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
