/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Multi Energy Shockwave Blast",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uWaves", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 4.0 },
    { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.02, "MIN": 0.0, "MAX": 0.08 },
    { "NAME": "uJaggedness", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.0, "MAX": 0.18 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
const float TWO_PI = 6.28318530718;

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    float loopT = mod(TIME * uSpeed, 8.0) * (TWO_PI / 8.0);
    float bassPeak = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float jagged = (abs(sin(theta * 8.0 + loopT * 2.0)) * 0.6 + abs(cos(theta * 16.0 - loopT)) * 0.4) * uJaggedness;

    vec3 col = vec3(0.0);
    for (int i = 0; i < 4; i++) {
        if (float(i) >= uWaves) break;
        float fi = float(i);
        float cycle = fract((TIME * uSpeed * 0.25) + fi / uWaves);
        float waveRadius = cycle * 0.85 * (1.0 + bassPeak * 0.4);
        float distR = abs(r - (waveRadius + jagged + uDispersion));
        float distG = abs(r - (waveRadius + jagged));
        float distB = abs(r - (waveRadius + jagged - uDispersion));

        float fade = (1.0 - cycle) * smoothstep(0.0, 0.08, cycle);
        float flash = 1.0 + bassPeak * 3.5;
        float cR = (0.003 / (distR + 0.004)) * fade * flash;
        float cG = (0.003 / (distG + 0.004)) * fade * flash;
        float cB = (0.003 / (distB + 0.004)) * fade * flash;

        col += vec3(cR * 1.1 + cG * 0.2, cG * 0.9 + cB * 0.2, cB * 1.3);
    }

    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
