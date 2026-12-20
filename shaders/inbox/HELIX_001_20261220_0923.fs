/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Double-Helix Strands and Ladder Bridges",
  "CREDIT": "Resolume VJ Specialist",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.5 },
    { "NAME": "uTwist", "TYPE": "float", "DEFAULT": 3.2, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uRungFreq", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 28.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.014, "MIN": 0.004, "MAX": 0.04 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float segDist(vec2 p, vec2 a, vec2 b) {
    vec2 pa = p - a, ba = b - a;
    float h = clamp(dot(pa, ba) / dot(ba, ba), 0.0, 1.0);
    return length(pa - ba * h);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);

    float angle = 0.52359877;
    mat2 rot = mat2(cos(angle), -sin(angle), sin(angle), cos(angle));
    vec2 p = rot * uv;

    float twistCoord = p.x * uTwist + t * 2.0;
    float y1 = sin(twistCoord) * 0.22;
    float y2 = -y1;
    float z1 = cos(twistCoord);
    float z2 = -z1;

    float dStrand1 = abs(p.y - y1);
    float dStrand2 = abs(p.y - y2);

    float w1 = 0.006 + 0.004 * (z1 * 0.5 + 0.5);
    float w2 = 0.006 + 0.004 * (z2 * 0.5 + 0.5);

    float core1 = smoothstep(w1, 0.0, dStrand1);
    float core2 = smoothstep(w2, 0.0, dStrand2);
    float glow1 = uGlow / max(dStrand1, 0.002) * (0.5 + 0.5 * z1);
    float glow2 = uGlow / max(dStrand2, 0.002) * (0.5 + 0.5 * z2);

    float rungCell = floor(p.x * uRungFreq);
    float rungCenterX = (rungCell + 0.5) / uRungFreq;
    float rungTwist = rungCenterX * uTwist + t * 2.0;
    float ry1 = sin(rungTwist) * 0.22;
    float ry2 = -ry1;
    float dRung = segDist(p, vec2(rungCenterX, ry1), vec2(rungCenterX, ry2));
    float rungCore = smoothstep(0.004, 0.0, dRung);
    float rungGlow = (uGlow * 0.8) / max(dRung, 0.002);

    float audioBoost = pow(clamp(uAudioMid, 0.0, 1.0), 2.5) * 2.8;
    vec3 cyan = vec3(0.0, 0.9, 1.0);
    vec3 emerald = vec3(0.0, 1.0, 0.6);
    vec3 white = vec3(1.0, 1.0, 1.0);

    vec3 strandCol = mix(cyan, emerald, sin(p.x * 2.0 + hueShift * 6.28) * 0.5 + 0.5);
    vec3 col = (core1 + core2) * white * 1.5 + (glow1 + glow2) * strandCol;
    col += ((rungCore * white) + rungGlow * strandCol * 0.8) * (1.0 + audioBoost);

    col *= smoothstep(1.15, 0.75, abs(uv.x));
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}
