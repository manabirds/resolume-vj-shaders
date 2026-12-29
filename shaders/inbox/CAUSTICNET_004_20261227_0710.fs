/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Deep underwater Layer 4 dual-plane volumetric optical caustic light network with 3D perspective wireframe rails, rotating camera, vertex dwell hotspots, and RGB prism dispersion.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.2, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uFocus", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.6, "MAX": 2.8 },
    { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.0, "MAX": 0.12 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
mat3 makeCamera3D(float ax, float ay, float az) {
    float cx = cos(ax); float sx = sin(ax);
    float cy = cos(ay); float sy = sin(ay);
    float cz = cos(az); float sz = sin(az);
    mat3 rx = mat3(1.0, 0.0, 0.0, 0.0, cx, -sx, 0.0, sx, cx);
    mat3 ry = mat3(cy, 0.0, sy, 0.0, 1.0, 0.0, -sy, 0.0, cy);
    mat3 rz = mat3(cz, -sz, 0.0, sz, cz, 0.0, 0.0, 0.0, 1.0);
    return rz * ry * rx;
}

float causticRidge(vec2 p, float tPhase, float surge) {
    const int WAVES = 7;
    float sumVal = 0.0;
    vec2 q = p;
    for (int i = 0; i < WAVES; i++) {
        float fi = float(i);
        float ang = fi * 0.8975979 + 0.35;
        vec2 dir = vec2(cos(ang), sin(ang));
        float freq = 1.0 + fi * 0.27;
        float w = sin(dot(q, dir) * freq + tPhase * (1.0 + 0.15 * fi) + surge * 0.8);
        sumVal += w * 0.32;
        q += vec2(-dir.y, dir.x) * w * 0.22;
    }
    return pow(1.0 / (abs(sumVal) + 0.04), uFocus);
}

vec3 causticRGB(vec2 p, float tPhase, float surge, float disp) {
    vec2 shift = normalize(p + vec2(0.001, 0.002)) * disp;
    float r = causticRidge(p + shift, tPhase, surge);
    float g = causticRidge(p, tPhase, surge);
    float b = causticRidge(p - shift, tPhase, surge);
    return vec3(r, g, b);
}

float railDist(vec2 p, vec2 a, vec2 b) {
    vec2 pa = p - a;
    vec2 ba = b - a;
    float h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-5), 0.0, 1.0);
    return length(pa - ba * h);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float bass = pow(clamp(audioBass, 0.0, 1.0), 2.5) * uAudioGain;
    float med = clamp(audioMed, 0.0, 1.0) * uAudioGain;
    float high = clamp(audioHigh, 0.0, 1.0) * uAudioGain;

    float loopT = TIME * 0.78539816 * uSpeed;
    mat3 cam = makeCamera3D(0.52 + 0.12 * sin(loopT), 0.22 * cos(loopT) + 0.18 * med, 0.15 * sin(loopT));

    // Project camera ray onto two perspective-tilted underwater wave planes
    vec3 rayD = normalize(vec3(uv, -1.55));
    vec3 planeN = normalize(cam * vec3(0.0, 0.18, 1.0));
    float dHit = max(abs(dot(rayD, planeN)), 0.14);

    float tNear = 1.25 / dHit;
    float tFar = 2.35 / dHit;
    vec3 pNear3D = transpose(cam) * (rayD * tNear);
    vec3 pFar3D = transpose(cam) * (rayD * tFar);

    vec2 drift = vec2(sin(loopT + med * 1.2), cos(loopT * 2.0)) * 0.45;
    vec2 uvNear = pNear3D.xy * uScale * 0.55 + drift;
    vec2 uvFar = pFar3D.xy * uScale * 0.95 - drift * 0.65;

    float dispAmt = uDispersion * (1.0 + 0.8 * high);
    vec3 cNear = causticRGB(uvNear, loopT, bass, dispAmt) * 0.075;
    vec3 cFar = causticRGB(uvFar, -loopT + 1.5, bass * 0.6, dispAmt * 1.3) * 0.045;

    // 3D perspective wireframe refraction cage with vertex dwell hotspots
    float cageRails = 0.0;
    float hotspots = 0.0;
    const int VERTS = 8;
    for (int k = 0; k < VERTS; k++) {
        float fk = float(k);
        float a0 = fk * 0.78539816 + loopT * 0.5;
        float a1 = (fk + 1.0) * 0.78539816 + loopT * 0.5;
        vec3 w0 = cam * vec3(0.9 * cos(a0), 0.9 * sin(a0), 0.35 * sin(a0 * 2.0 + loopT));
        vec3 w1 = cam * vec3(0.9 * cos(a1), 0.9 * sin(a1), 0.35 * sin(a1 * 2.0 + loopT));
        float z0 = max(2.2 - w0.z, 0.4);
        float z1 = max(2.2 - w1.z, 0.4);
        vec2 s0 = w0.xy * 1.55 / z0;
        vec2 s1 = w1.xy * 1.55 / z1;

        float atten = exp(-0.5 * (z0 + z1) * 0.45);
        float dLine = railDist(uv, s0, s1);
        cageRails += exp(-dLine * 65.0) * atten;
        float dwell = 0.5 + 0.5 * sin(loopT * 2.0 - fk * 0.78539816);
        hotspots += exp(-length(uv - s0) * 34.0) * atten * (0.4 + 0.8 * dwell + high);
    }

    float depthFog = exp(-length(uv) * 0.95);
    vec3 abyssDeep = vec3(0.008, 0.025, 0.075);
    vec3 abyssMid = vec3(0.020, 0.145, 0.270);
    vec3 bgCol = mix(abyssDeep, abyssMid, depthFog * (0.65 + 0.35 * sin(uv.y * 2.0 + loopT)));

    vec3 nearTint = vec3(0.45, 0.92, 1.00);
    vec3 farTint = vec3(0.18, 0.48, 0.96);
    vec3 prismSpark = vec3(0.95, 0.78, 1.00);

    vec3 netCol = cNear * nearTint * depthFog + cFar * farTint * exp(-tFar * 0.35);
    netCol += vec3(0.28, 0.78, 0.98) * cageRails * 0.42;
    netCol += prismSpark * hotspots * (0.45 + 0.65 * high);

    vec3 col = bgCol + netCol * (0.75 + uGlow * 0.95) * (1.0 + 0.55 * bass);
    col = (1.0 - exp(-col * 1.3));
    float alpha = 1.0;
    gl_FragColor = vec4(col, alpha);
}
