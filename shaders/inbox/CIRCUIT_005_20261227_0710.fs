/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Symmetrical procedural PCB traces with chamfered Manhattan routing, solder vias, data packets, and multi-octave warped iso-contours [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.2 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uTraceDensity", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 16.0 },
    { "NAME": "uPacketRate", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uCenterDim", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.25, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float hash21(vec2 p) {
    p = fract(p * vec2(127.1, 311.7));
    p += dot(p, p + 34.5);
    return fract(p.x * p.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    vec2 q = abs(uv) / max(uScale, 0.3);

    float bass = pow(clamp(max(audioBass, uAudioLow), 0.0, 1.0), 2.5);
    float mid = pow(clamp(max(audioMed, uAudioMid), 0.0, 1.0), 2.5);
    float high = pow(clamp(max(audioHigh, uAudioHigh), 0.0, 1.0), 2.5);

    float tau = TIME * 0.78539816339;
    float drive = tau * (1.0 + floor(uSpeed * 2.0 + 0.5));

    vec2 grid = q * uTraceDensity;
    vec2 cellId = floor(grid);
    vec2 f = fract(grid) - 0.5;
    float ch = hash21(cellId);

    float dHoriz = abs(f.y);
    float dVert = abs(f.x);
    float dDiag = abs(f.x - sign(ch - 0.5) * f.y) * 0.70710678;

    float dTrace = ch < 0.35 ? dHoriz : (ch < 0.7 ? dVert : min(dDiag, min(dHoriz, dVert) + 0.12));
    float fwTrace = max(fwidth(dTrace), 0.002);
    float traceMask = smoothstep(fwTrace * 2.2, 0.0, dTrace);

    float viaDist = abs(length(f) - 0.16);
    float fwVia = max(fwidth(viaDist), 0.002);
    float viaRing = smoothstep(fwVia * 2.0, 0.0, viaDist) * step(0.62, ch);

    float packetCoord = fract(grid.x + grid.y) * 0.5 + ch;
    float packetPhase = mod(ch + TIME * uPacketRate * (0.5 + uSpeed * 0.5), 1.0);
    float packetSpot = exp(-abs(fract(packetCoord) - packetPhase) * 18.0) * (0.6 + 1.4 * bass);

    vec2 wp = q * 3.4;
    const int WARP_OCT = 3;
    for (int i = 0; i < WARP_OCT; i++) {
        float freq = pow(1.85, float(i));
        wp += 0.24 * vec2(sin(wp.y * freq + drive), cos(wp.x * freq - drive)) / freq;
    }
    float warpField = sin(wp.x * 2.2 + wp.y * 1.9) * cos(wp.y * 2.1 - tau);
    float isoFrac = abs(fract(warpField * 2.0 + 0.25 * sin(tau)) - 0.5);
    float fwIso = max(fwidth(warpField * 2.0), 0.004);
    float isoFilament = smoothstep(fwIso * 1.9, 0.0, isoFrac) * (0.35 + 0.65 * mid);

    vec3 cyanTrace = vec3(0.08, 0.85, 1.0);
    vec3 magentaData = vec3(0.95, 0.22, 0.85);
    vec3 warpGold = vec3(0.32, 0.68, 1.0);

    vec3 traceCol = mix(cyanTrace, magentaData, step(0.5, ch)) * (traceMask * 0.75 + viaRing * 0.9);
    traceCol += vec3(0.92, 0.98, 1.0) * packetSpot * (traceMask + exp(-dTrace * 22.0) * 0.35 * uGlow);
    traceCol += warpGold * isoFilament * (0.45 + 0.55 * high) * (0.6 + uGlow * 0.5);

    float centerMask = mix(1.0, smoothstep(0.32, 0.48, length(uv)), uCenterDim);
    float outerFade = smoothstep(0.92, 0.5, length(uv));

    vec3 col = traceCol * centerMask * outerFade;
    col = (1.0 - exp(-col * 1.3));

    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
