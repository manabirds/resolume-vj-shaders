/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Sacred geometry 3D perspective star polygon chord lattice with rotating camera matrix, vertex dwell hotspots, and center logo safe zone [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.35, "MAX": 0.72 },
    { "NAME": "uVertices", "TYPE": "float", "DEFAULT": 12.0, "MIN": 8.0, "MAX": 16.0 },
    { "NAME": "uChordStep", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 7.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float segDist2D(vec2 p, vec2 a, vec2 b) {
    vec2 pa = p - a;
    vec2 ba = b - a;
    float h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-6), 0.0, 1.0);
    return length(pa - ba * h);
}

mat3 rotEuler(float ax, float ay, float az) {
    float sx = sin(ax), cx = cos(ax);
    float sy = sin(ay), cy = cos(ay);
    float sz = sin(az), cz = cos(az);
    mat3 rx = mat3(1.0, 0.0, 0.0, 0.0, cx, -sx, 0.0, sx, cx);
    mat3 ry = mat3(cy, 0.0, sy, 0.0, 1.0, 0.0, -sy, 0.0, cy);
    mat3 rz = mat3(cz, -sz, 0.0, sz, cz, 0.0, 0.0, 0.0, 1.0);
    return rz * ry * rx;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

    float cyc = (uSpeed <= 0.001) ? 0.0 : max(1.0, floor(uSpeed * 4.0 + 0.5));
    float loopPhase = fract(TIME / 8.0) * 6.28318530718 * cyc;

    float bass = pow(clamp(max(audioBass, uAudioLow), 0.0, 1.0), 2.5);
    float med  = pow(clamp(max(audioMed, uAudioMid), 0.0, 1.0), 2.5);
    float high = pow(clamp(max(audioHigh, uAudioHigh), 0.0, 1.0), 2.5);

    float safeGap = max(uCenterGap, 0.35);
    float rUV = length(uv);
    float safeMask = smoothstep(safeGap * 0.93, safeGap * 1.07, rUV);

    float nVerts = clamp(floor(uVertices + 0.5), 8.0, 16.0);
    float kStep  = clamp(floor(uChordStep + 0.5), 2.0, floor((nVerts - 1.0) * 0.5));
    float sector = 6.28318530718 / nVerts;

    mat3 camRot = rotEuler(0.32 * sin(loopPhase) + 0.25 * med, 0.35 * cos(loopPhase), loopPhase * 0.5);
    float camDist = 2.4;
    float baseR = (safeGap + 0.26) * uScale * (1.0 + 0.08 * bass);

    const int MAX_VERTS = 16;
    float fw = max(fwidth(rUV), 0.0015);
    vec3 accumCol = vec3(0.0);

    for (int i = 0; i < MAX_VERTS; i++) {
        if (i >= int(nVerts)) break;
        float a0 = float(i) * sector;
        float a1 = float(i + int(kStep)) * sector;
        float z0 = 0.22 * sin(a0 * 2.0 + loopPhase);
        float z1 = 0.22 * sin(a1 * 2.0 + loopPhase);

        vec3 v0 = camRot * vec3(cos(a0) * baseR, sin(a0) * baseR, z0);
        vec3 v1 = camRot * vec3(cos(a1) * baseR, sin(a1) * baseR, z1);

        float invZ0 = camDist / max(camDist - v0.z, 0.45);
        float invZ1 = camDist / max(camDist - v1.z, 0.45);
        vec2 p0 = v0.xy * invZ0;
        vec2 p1 = v1.xy * invZ1;

        float dChord = segDist2D(uv, p0, p1);
        float depthAtt = 0.5 * (invZ0 + invZ1);
        float rail = (1.0 - smoothstep(0.004, 0.004 + fw * 1.8, dChord)) * depthAtt;
        float glow = exp(-dChord * 42.0) * 0.35 * depthAtt * uGlow;

        float dNode = length(uv - p0);
        float dwell = exp(-dNode * 34.0) * invZ0 * (0.55 + 1.35 * high);

        float radialMix = clamp((rUV - safeGap) / 0.45, 0.0, 1.0);
        vec3 railTint = mix(vec3(0.88, 0.98, 1.0), mix(vec3(0.08, 0.88, 0.95), vec3(0.68, 0.38, 0.98), radialMix), smoothstep(0.1, 0.85, radialMix));
        accumCol += railTint * (rail * 0.75 + glow) * (0.8 + 0.7 * bass);
        accumCol += vec3(1.0, 0.94, 0.78) * dwell * 0.85;
    }

    float foldAng = abs(mod(atan(uv.y, uv.x + 1e-6) + 0.5 * sector, sector) - 0.5 * sector);
    float outerRingDist = abs(rUV - (safeGap + 0.32) * uScale) + 0.02 * cos(foldAng * nVerts);
    float outerRing = 1.0 - smoothstep(0.005, 0.005 + fw * 1.6, outerRingDist);
    accumCol += vec3(0.95, 0.72, 0.35) * outerRing * (0.45 + 0.75 * high);

    vec3 col = accumCol * safeMask;
    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
