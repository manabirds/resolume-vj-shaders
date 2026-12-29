/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "An Apollonian gasket fractal packs tangent-circle rings inward toward infinity, glowing with neon outlines against a deep black background.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.5 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uFoldOffset", "TYPE": "float", "DEFAULT": 0.0, "MIN": -0.5, "MAX": 0.5 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.004, "MAX": 0.04 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    vec2 p = uv * (uScale + pow(clamp(uAudioLow, 0.0, 1.0), 2.5) * 0.8);
    float s = 1.0;
    float d = 1e5;
    for (int i = 0; i < 7; i++) {
        p = abs(p - floor(p + 0.5 + uFoldOffset)) * 2.0 - p;
        float r2 = max(dot(p, p), 0.0001);
        p /= r2;
        s *= 2.0 / r2;
        d = min(d, abs(length(p) - 1.0) / s);
    }
    vec3 col = vec3(0.0);
    float luma = smoothstep(0.0, uGlow, d);
    col += vec3(0.0, 0.9, 1.0) * (1.0 - luma);
    col += vec3(1.0, 0.8, 0.2) * (1.0 - smoothstep(0.0, uGlow * 2.5, d));
    col = acesApprox(col);
    float l = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
