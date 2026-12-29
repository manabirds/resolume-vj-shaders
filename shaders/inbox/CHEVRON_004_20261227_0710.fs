/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Symmetrical V-shaped geometric chevron laser frames flanking a clean center logo safe zone with DMX side rail chase [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.2 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uSlope", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "uSpacing", "TYPE": "float", "DEFAULT": 0.22, "MIN": 0.08, "MAX": 0.6 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.35, "MAX": 0.75 },
    { "NAME": "uDirection", "TYPE": "float", "DEFAULT": 1.0, "MIN": -1.0, "MAX": 1.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.25, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float hash11(float p) {
    p = fract(p * 0.1031);
    p *= p + 33.33;
    p *= p + p;
    return fract(p);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    vec2 fp = vec2(abs(uv.x), abs(uv.y)) / max(uScale, 0.3);

    float bass = pow(clamp(max(audioBass, uAudioLow), 0.0, 1.0), 2.5);
    float mid = pow(clamp(max(audioMed, uAudioMid), 0.0, 1.0), 2.5);
    float high = pow(clamp(max(audioHigh, uAudioHigh), 0.0, 1.0), 2.5);

    float tau = TIME * 0.78539816339;
    float dir = uDirection >= 0.0 ? 1.0 : -1.0;
    float scroll = (TIME * uSpeed + sin(tau) * 0.15) * dir;

    float diag = fp.x + fp.y * uSlope - scroll * uSpacing * 2.0;
    float bandIdx = floor(diag / uSpacing);
    float dChev = (fract(diag / uSpacing) - 0.5) * uSpacing;

    float fw = max(fwidth(dChev), 0.0015);
    float lineSharp = smoothstep(fw * 2.2, 0.0, abs(dChev));
    float lineHalo = exp(-abs(dChev) * 32.0) * uGlow * 0.55;

    float segCell = floor(fp.y * 16.0);
    float segFract = fract(fp.y * 16.0) - 0.5;
    float segHash = hash11(segCell + bandIdx * 7.3);
    float dmxWave = pow(max(0.0, sin(segHash * 6.2831853 + bandIdx * 0.8 - tau * 4.0 * dir)), 5.0);
    float segMask = mix(0.45, 1.0, smoothstep(0.45, 0.22, abs(segFract)) * dmxWave);

    float safeGap = max(uCenterGap, 0.35);
    float centerMask = smoothstep(safeGap, safeGap + 0.08, fp.x + fp.y * 0.45);
    float outerFade = smoothstep(0.92, 0.55, length(uv));

    vec3 cyan = vec3(0.08, 0.86, 1.0);
    vec3 royalViolet = vec3(0.28, 0.32, 1.0);
    vec3 chevTone = mix(royalViolet, cyan, 0.5 + 0.5 * sin(bandIdx * 1.1 + mid * 2.0));

    vec3 beamCol = chevTone * (lineSharp * 0.9 + lineHalo) * (0.75 + 1.15 * bass) * segMask;
    beamCol += vec3(0.92, 0.98, 1.0) * lineSharp * (0.35 + 0.7 * dmxWave + high * 0.5);

    float railDist = abs(abs(uv.x) - 0.46);
    float rCell = floor(uv.y * 26.0);
    float rFract = fract(uv.y * 26.0) - 0.5;
    float rHash = hash11(rCell + 31.1);
    float rChase = pow(max(0.0, sin(rHash * 6.2831853 - tau * 4.0 * dir)), 6.0);
    float rSeg = smoothstep(0.44, 0.22, abs(rFract));
    float railCore = exp(-railDist * 130.0) * (0.35 + 1.2 * rChase);
    float railHalo = exp(-railDist * 20.0) * (0.1 + 0.55 * rChase) * uGlow;
    vec3 railCol = mix(cyan, vec3(0.95, 0.98, 1.0), rChase) * (railCore + railHalo) * rSeg;

    vec3 col = (beamCol * centerMask + railCol) * outerFade;
    col = (1.0 - exp(-col * 1.3));

    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
