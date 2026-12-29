/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Symmetrical V-shaped geometric chevron laser frames flanking a pitch-black center logo safe zone with multi-octave trigonometric domain warping.",
  "CATEGORIES": ["Generator"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.2, "MIN": 0.5, "MAX": 6.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uSlope", "TYPE": "float", "DEFAULT": 1.15, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uSpacing", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.12, "MAX": 0.8 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.2, "MAX": 0.75 },
    { "NAME": "uDirection", "TYPE": "float", "DEFAULT": 1.0, "MIN": -1.0, "MAX": 1.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

    float bass = pow(clamp(max(audioBass, uAudioLow), 0.0, 1.0), 2.5);
    float mid  = pow(clamp(max(audioMed, uAudioMid), 0.0, 1.0), 2.5);
    float high = pow(clamp(max(audioHigh, uAudioHigh), 0.0, 1.0), 2.5);

    float t8 = TIME * (6.28318530718 / 8.0);
    vec2 q = vec2(abs(uv.x), abs(uv.y)) * uScale;

    vec2 wq = q;
    float amp = 0.075 + 0.045 * mid;
    float freq = 2.1;
    const int OCTAVES = 3;
    for (int i = 0; i < OCTAVES; i++) {
        wq += amp * vec2(sin(wq.y * freq + t8), cos(wq.x * freq - t8));
        amp *= 0.5;
        freq *= 1.85;
    }

    float dir = (uDirection >= 0.0) ? 1.0 : -1.0;
    float spacing = max(uSpacing, 0.05);
    float diag = wq.x * uSlope + wq.y;
    float scroll = TIME * uSpeed * dir + 0.2 * sin(t8) * dir;
    float phaseVal = diag / spacing - scroll;
    float tri = abs(fract(phaseVal) - 0.5) * spacing;

    float d = tri;
    float aa = abs(d) / max(fwidth(diag), 1e-4);
    float core = 1.0 - smoothstep(0.0, 1.85, aa);
    float halo = exp(-aa * 0.28) * 0.65;

    float centerDist = abs(uv.x) + abs(uv.y) * 0.25;
    float safeMask = smoothstep(uCenterGap, uCenterGap + 0.14, centerDist);

    float bandIdx = floor(phaseVal);
    float bandShade = 0.5 + 0.5 * sin(bandIdx * 1.35 + t8);
    float beatBoost = 1.0 + bass * 2.1 + high * 0.95;

    vec3 cyanCol = vec3(0.15, 0.92, 1.0);
    vec3 royalCol = vec3(0.32, 0.36, 1.0);
    vec3 beamCol = mix(royalCol, cyanCol, bandShade);

    vec3 col = beamCol * halo * uGlow * beatBoost;
    col += vec3(0.95, 0.98, 1.0) * core * uGlow * (0.9 + bass * 1.5);
    col *= safeMask;

    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
