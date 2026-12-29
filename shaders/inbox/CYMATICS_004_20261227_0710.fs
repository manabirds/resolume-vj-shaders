/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "3D perspective Bessel circular membrane cymatic standing-wave nodal rails with depth attenuation, vertex dwell hotspots, and center logo safe zone. [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uRadialFreq", "TYPE": "float", "DEFAULT": 14.0, "MIN": 4.0, "MAX": 32.0 },
    { "NAME": "uAngularOrder", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 16.0 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.40, "MIN": 0.35, "MAX": 0.70 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
mat3 rotMatrix3D(float ax, float ay, float az) {
    float cx = cos(ax); float sx = sin(ax);
    float cy = cos(ay); float sy = sin(ay);
    float cz = cos(az); float sz = sin(az);
    mat3 rx = mat3(1.0, 0.0, 0.0, 0.0, cx, -sx, 0.0, sx, cx);
    mat3 ry = mat3(cy, 0.0, sy, 0.0, 1.0, 0.0, -sy, 0.0, cy);
    mat3 rz = mat3(cz, -sz, 0.0, sz, cz, 0.0, 0.0, 0.0, 1.0);
    return rz * ry * rx;
}

vec3 projectPoint3D(vec3 p, mat3 cam) {
    vec3 q = cam * p;
    float depth = 2.6 - q.z;
    float invZ = 1.9 / max(depth, 0.45);
    return vec3(q.xy * invZ, depth);
}

float segDist2D(vec2 p, vec2 a, vec2 b) {
    vec2 pa = p - a;
    vec2 ba = b - a;
    float h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-5), 0.0, 1.0);
    return length(pa - ba * h);
}

float besselAsymp(float kr, float n) {
    float env = inversesqrt(max(kr, 0.35));
    float phase = kr - n * 1.5707963 - 0.7853981;
    return env * cos(phase) * smoothstep(0.0, 0.55, kr);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float screenR = length(uv);
    float bass = pow(clamp(audioBass, 0.0, 1.0), 2.5) * uAudioGain;
    float med = clamp(audioMed, 0.0, 1.0) * uAudioGain;
    float high = clamp(audioHigh, 0.0, 1.0) * uAudioGain;

    float loopT = TIME * 0.78539816 * uSpeed;
    float tiltX = 0.42 + 0.16 * sin(loopT);
    float tiltY = 0.36 * cos(loopT) + 0.25 * med;
    float spinZ = loopT * 0.5;
    mat3 cam = rotMatrix3D(tiltX, tiltY, spinZ);

    // Intersect screen ray with rotated membrane plane (local z = 0)
    vec3 rayO = vec3(0.0, 0.0, 2.6);
    vec3 rayD = normalize(vec3(uv, -1.9));
    vec3 planeN = cam * vec3(0.0, 0.0, 1.0);
    float denom = dot(rayD, planeN);
    float hitT = -dot(rayO, planeN) / (sign(denom) * max(abs(denom), 0.08));
    vec3 worldHit = rayO + rayD * hitT;
    vec3 localHit = transpose(cam) * worldHit;

    float r = length(localHit.xy);
    float theta = atan(localHit.y, localHit.x);
    float depthFade = exp(-max(hitT - 1.8, 0.0) * 0.42);

    const int MODES = 5;
    float nBase = floor(uAngularOrder + 0.5);
    float kBase = uRadialFreq * (1.0 + 0.22 * bass);
    float field = 0.0;
    float overtone = 0.0;

    for (int i = 0; i < MODES; i++) {
        float fi = float(i);
        float n = nBase + fi * 2.0;
        float k = kBase * (0.72 + 0.24 * fi);
        float phi = loopT * (1.0 + 0.5 * fi) + med * (1.4 + fi * 0.6);
        float w = 1.0 / (1.0 + fi * 0.55);
        float modeVal = besselAsymp(k * r, n) * cos(n * theta + phi);
        field += w * modeVal;
        overtone += w * abs(cos((n + 2.0) * theta - phi * 1.5)) * high;
    }

    float grad = max(fwidth(field), 1e-4);
    float nodalDist = abs(field) / grad;
    float filament = smoothstep(2.2, 0.35, nodalDist) + 0.45 * exp(-nodalDist * 0.45);

    // 3D perspective wireframe cymatic ring & nodal dwell hotspots
    float railGlow = 0.0;
    float hotspotGlow = 0.0;
    const int RAILS = 10;
    float ringRad = max(uCenterGap + 0.16, 0.55) + 0.08 * bass;
    for (int j = 0; j < RAILS; j++) {
        float a0 = float(j) * 0.62831853 + spinZ * 0.5;
        float a1 = float(j + 1) * 0.62831853 + spinZ * 0.5;
        float zWave0 = 0.08 * sin(a0 * 2.0 + loopT * 2.0);
        float zWave1 = 0.08 * sin(a1 * 2.0 + loopT * 2.0);
        vec3 p0 = projectPoint3D(vec3(ringRad * cos(a0), ringRad * sin(a0), zWave0), cam);
        vec3 p1 = projectPoint3D(vec3(ringRad * cos(a1), ringRad * sin(a1), zWave1), cam);
        vec3 pOuter = projectPoint3D(vec3((ringRad + 0.24) * cos(a0), (ringRad + 0.24) * sin(a0), -zWave0), cam);

        float dSeg = segDist2D(uv, p0.xy, p1.xy);
        float dSpoke = segDist2D(uv, p0.xy, pOuter.xy);
        float dAtten = exp(-max(0.5 * (p0.z + p1.z) - 1.6, 0.0) * 0.45);
        railGlow += (exp(-dSeg * 95.0) + 0.7 * exp(-dSpoke * 90.0)) * dAtten;

        float dVert = length(uv - p0.xy);
        float dwell = 0.5 + 0.5 * sin(loopT * 2.0 - float(j) * 0.62831853);
        hotspotGlow += exp(-dVert * 42.0) * (0.4 + 0.9 * dwell + 0.8 * high) * dAtten;
    }

    float safeMask = smoothstep(uCenterGap - 0.03, uCenterGap + 0.05, screenR);
    float outerFade = 1.0 - smoothstep(0.75, 1.15, screenR);
    float totalEnergy = (filament * depthFade + railGlow * 0.65) * safeMask * outerFade;

    vec3 colDeep = vec3(0.08, 0.16, 0.58);
    vec3 colCyan = vec3(0.05, 0.82, 1.00);
    vec3 colIce = vec3(0.88, 0.97, 1.00);
    vec3 colViolet = vec3(0.62, 0.25, 0.98);

    float toneMix = clamp(0.5 + 0.5 * sin(r * 9.0 - loopT + field * 2.0), 0.0, 1.0);
    vec3 baseCol = mix(colDeep, colCyan, smoothstep(0.1, 0.85, totalEnergy));
    baseCol = mix(baseCol, colViolet, toneMix * 0.35);
    baseCol += colIce * (hotspotGlow * 0.85 + overtone * 0.18 * filament) * safeMask;

    vec3 col = baseCol * totalEnergy * (0.75 + uGlow * 0.95) + colIce * hotspotGlow * safeMask * 0.45 * uGlow;
    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
