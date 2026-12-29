/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Procedural kaleidoscopic PCB circuit trace network with 45-degree Manhattan routing, solder vias, and synchronized data pulses.",
  "CATEGORIES": ["Generator"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.5, "MAX": 12.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uTraceDensity", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.1, "MAX": 1.0 },
    { "NAME": "uPacketRate", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uCenterDim", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float hash21C(vec2 p) {
    vec3 p3 = fract(vec3(p.xyx) * 0.1031);
    p3 += dot(p3, p3.yzx + 33.33);
    return fract((p3.x + p3.y) * p3.z);
}

vec2 foldKaleido(vec2 p, float sectors) {
    float r = length(p);
    float a = atan(p.y, p.x + 1e-6);
    float sector = 6.28318530718 / sectors;
    a = mod(a, sector);
    a = abs(a - 0.5 * sector);
    return vec2(cos(a), sin(a)) * r;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

    float bass = pow(clamp(max(audioBass, uAudioLow), 0.0, 1.0), 2.5);
    float mid  = pow(clamp(max(audioMed, uAudioMid), 0.0, 1.0), 2.5);
    float high = pow(clamp(max(audioHigh, uAudioHigh), 0.0, 1.0), 2.5);

    float t8 = TIME * (6.28318530718 / 8.0);
    vec2 sym = foldKaleido(abs(uv), 8.0);
    vec2 g = sym * uScale + vec2(0.05 * sin(t8), 0.05 * cos(t8));

    vec2 cid = floor(g);
    vec2 f = fract(g) - 0.5;
    float h1 = hash21C(cid);
    float h2 = hash21C(cid + 19.37);

    float dHoriz = abs(f.y);
    float dVert  = abs(f.x);
    float dDiag  = abs(abs(f.x) - abs(f.y)) * 0.70710678;

    float dTrace = (h1 < 0.34) ? dHoriz : ((h1 < 0.68) ? dVert : dDiag);
    float activeMask = step(1.0 - uTraceDensity, h2);

    float fwCont = max(length(fwidth(g)), 1e-4);
    float aaTrace = abs(dTrace - 0.025) / max(fwCont, 1e-4);
    float traceLine = (1.0 - smoothstep(0.0, 1.6, aaTrace)) * activeMask;
    float traceHalo = exp(-abs(dTrace) * 26.0) * 0.35 * activeMask;

    float dVia = abs(length(f) - 0.16);
    float aaVia = abs(dVia) / max(fwCont, 1e-4);
    float viaRing = (1.0 - smoothstep(0.0, 1.7, aaVia)) * step(0.55, h1) * activeMask;

    float along = (h1 < 0.34) ? (f.x + 0.5) : ((h1 < 0.68) ? (f.y + 0.5) : (f.x + f.y + 1.0) * 0.5);
    float packetPos = mod(h2 + TIME * uPacketRate * (0.6 + uSpeed * 0.4) + t8 / 6.28318530718, 1.0);
    float distP = min(abs(along - packetPos), 1.0 - abs(along - packetPos));
    float packet = exp(-distP * 22.0) * (1.0 + bass * 2.4 + mid * 0.9);

    vec3 traceCol = mix(vec3(0.04, 0.48, 0.85), vec3(0.28, 0.92, 1.0), h1);
    vec3 pktCol   = mix(vec3(0.35, 1.0, 1.0), vec3(1.0, 0.32, 0.88), step(0.5, h2));

    vec3 col = traceCol * (traceLine * 0.75 + traceHalo) * uGlow;
    col += pktCol * (traceLine + traceHalo * 0.6) * packet * uGlow;
    col += vec3(0.95, 0.98, 1.0) * viaRing * (0.7 + high * 1.5) * uGlow;

    float safeRadius = mix(0.18, 0.46, uCenterDim);
    float safeMask = mix(1.0, smoothstep(safeRadius, safeRadius + 0.14, length(uv)), step(0.01, uCenterDim));
    col *= safeMask;

    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
