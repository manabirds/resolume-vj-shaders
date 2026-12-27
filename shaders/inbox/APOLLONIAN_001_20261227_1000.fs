/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "An Apollonian gasket packs infinitely nested tangent circles of glowing neon contours inside a centered circular boundary floating on pure black. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.5 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uFoldOffset", "TYPE": "float", "DEFAULT": 0.0, "MIN": -0.5, "MAX": 0.5 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.004, "MAX": 0.04 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    vec2 p = uv * uScale;
    float t = mod(TIME * uSpeed * 0.3, 8.0);
    float s = 1.0;
    float minDist = 10.0;
    for (int i = 0; i < 7; i++) {
        p = abs(p) / clamp(dot(p, p), 0.1, 1.0) - vec2(1.0 + uFoldOffset * sin(t));
        s *= 1.2;
        minDist = min(minDist, abs(length(p) - 0.5) / s);
    }
    float line = smoothstep(uGlow, 0.0, minDist);
    float audioMod = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    vec3 col = vec3(0.0, 1.0, 0.8) * line * (1.0 + audioMod * 2.5);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
