/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer4 / Main Visual] A lightweight KIFS folded fractal structure unfolds infinitely along the ray path.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.35, "MIN": 1.6, "MAX": 3.1 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uOrbitTint", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    vec3 col = vec3(0.0);
    float t = TIME * uSpeed + shapeAudio(uAudioGain);
    vec3 p = vec3(uv, t * 0.2);
    float accum = 0.0;
    for (int i = 0; i < 5; i++) {
        p = abs(p) / dot(p, p) - 0.6;
        accum += length(p);
    }
    col = 0.5 + 0.5 * sin(accum * vec3(0.3, 0.6, 0.9) + vec3(0.0, 2.0, 4.0));
    col *= uGlow;
    col = acesApprox(col);
    gl_FragColor = vec4(col, 1.0);
}
