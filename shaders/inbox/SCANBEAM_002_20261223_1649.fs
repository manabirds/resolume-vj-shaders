/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Razor-sharp sweeping laser scan beams and volumetric light streaks.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 5.0 }, { "NAME": "uBeamCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 1.0, "MAX": 16.0 }, { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uSharpness", "TYPE": "float", "DEFAULT": 18.0, "MIN": 4.0, "MAX": 40.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
#define PI 3.14159265359
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (2.0 * PI / 8.0);
    vec3 col = vec3(0.0);
    float audio = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    for (int i = 0; i < 16; i++) {
        if (float(i) >= uBeamCount) continue;
        float fi = float(i);
        float angle = t * (0.5 + fi * 0.13) + fi * (2.0 * PI / max(uBeamCount, 1.0));
        vec2 dir = vec2(cos(angle), sin(angle));
        float d = abs(dot(uv, dir)) * uSpread;
        float beam = pow(max(0.0, 1.0 - d * uSharpness), 2.0);
        vec3 bCol = mix(vec3(0.0, 1.0, 0.8), vec3(1.0, 0.2, 0.9), fract(fi * 0.37));
        if (mod(fi, 2.0) == 0.0) bCol = vec3(1.0, 1.0, 1.0);
        col += bCol * beam * (0.6 + audio * 1.8);
    }
    col = smoothstep(0.02, 0.08, col);
    col = (1.0 - exp(-col * 1.3));
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
