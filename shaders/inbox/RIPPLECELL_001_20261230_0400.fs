/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Multiple overlapping wave sources generate standing-wave interference patterns quantized onto an anti-aliased diamond lattice matrix.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 24.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uCellCollapse", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    vec2 gv = uv * uScale;
    float waveSum = 0.0;
    for (int i = 0; i < 5; i++) {
        float ang = float(i) * 1.2566;
        vec2 pos = vec2(cos(t + ang), sin(t * 0.7 + ang)) * 0.4;
        waveSum += sin(length(uv - pos) * 18.0 - t * 4.0);
    }
    float amp = waveSum * waveSum * 0.2;
    vec2 cell = fract(gv + vec2(amp * uCellCollapse)) - 0.5;
    float grid = max(abs(cell.x), abs(cell.y));
    float fw = length(fwidth(gv));
    float line = smoothstep(0.48 - fw * 2.0, 0.48 + fw * 2.0, grid);
    vec3 col = vec3(0.0, 0.85, 1.0) * amp * uGlow + vec3(0.9, 0.1, 0.6) * (1.0 - line) * 0.5;
    col = acesApprox(col);
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
