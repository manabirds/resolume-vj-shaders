/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Lightweight KIFS Mandelbox fractal interior with orbit-trap palette and 3D rotating wireframe rails [Layer4 / Main Visual]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.35, "MIN": 1.6, "MAX": 3.1 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uOrbitTint", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uWireframe", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
const float TAU = 6.28318530718;
const int MAX_STEPS = 42;
const int FOLD_ITERS = 6;
const int RAIL_SEGMENTS = 12;

float shapedFft(float v) {
    return pow(clamp(v, 0.0, 1.0), 2.5);
}

vec3 acesApprox(vec3 x) {
    float a = 2.51;
    float b = 0.03;
    float c = 2.43;
    float d = 0.59;
    float e = 0.14;
    return clamp((x * (a * x + b)) / (x * (c * x + d) + e), 0.0, 1.0);
}

mat3 rotMat3D(float yaw, float pitch) {
    float cy = cos(yaw);
    float sy = sin(yaw);
    float cp = cos(pitch);
    float sp = sin(pitch);
    return mat3(
        cy, 0.0, -sy,
        sy * sp, cp, cy * sp,
        sy * cp, -sp, cy * cp
    );
}

float sdMandelbox(vec3 pos, float foldScale, out float minTrap) {
    vec4 p = vec4(pos, 1.0);
    vec4 p0 = p;
    minTrap = 1e5;
    for (int i = 0; i < FOLD_ITERS; i++) {
        p.xyz = clamp(p.xyz, -1.0, 1.0) * 2.0 - p.xyz;
        float r2 = max(dot(p.xyz, p.xyz), 1e-4);
        minTrap = min(minTrap, r2);
        if (r2 < 0.25) {
            p *= 4.0;
        } else if (r2 < 1.0) {
            p /= r2;
        }
        p = p * foldScale + p0;
    }
    return (length(p.xyz) - 1.0) / max(abs(p.w), 1e-4);
}

float sdSegment(vec2 p, vec2 a, vec2 b) {
    vec2 pa = p - a;
    vec2 ba = b - a;
    float h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-5), 0.0, 1.0);
    return length(pa - ba * h);
}

vec3 wireCageOverlay(vec2 uv, mat3 camRot, float tHit, float cyc, float highVal) {
    vec3 acc = vec3(0.0);
    for (int i = 0; i < RAIL_SEGMENTS; i++) {
        float a0 = (float(i) / float(RAIL_SEGMENTS)) * TAU;
        float a1 = (float(i + 1) / float(RAIL_SEGMENTS)) * TAU;
        vec3 p0 = camRot * vec3(cos(a0) * 1.15, sin(a0) * 1.15, 1.65 + 0.35 * sin(a0 * 2.0 + cyc));
        vec3 p1 = camRot * vec3(cos(a1) * 1.15, sin(a1) * 1.15, 1.65 + 0.35 * sin(a1 * 2.0 + cyc));
        if (p0.z > 0.35 && p1.z > 0.35) {
            vec2 s0 = p0.xy / p0.z;
            vec2 s1 = p1.xy / p1.z;
            float d = sdSegment(uv, s0, s1);
            float aa = max(fwidth(d), 0.002);
            float wire = smoothstep(0.012 + aa, 0.001, d) + exp(-d * 60.0) * 0.25;
            float vertexHot = exp(-length(uv - s0) * 32.0) * (0.4 + highVal * 1.2);
            float depthAtten = exp(-p0.z * 0.45) * smoothstep(0.2, 1.2, tHit);
            vec3 railTone = mix(vec3(0.12, 0.88, 1.0), vec3(0.95, 0.28, 0.85), 0.5 + 0.5 * sin(a0 + cyc));
            acc += railTone * (wire + vertexHot) * depthAtten;
        }
    }
    return acc;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float bass = shapedFft(audioBass) * uAudioGain;
    float mid = shapedFft(audioMed) * uAudioGain;
    float high = shapedFft(audioHigh) * uAudioGain;

    float cyc = TIME * (TAU / 8.0);
    float foldScale = uScale + 0.16 * sin(cyc) * (0.4 + mid) + bass * 0.22;

    mat3 camRot = rotMat3D(cyc * (0.4 + uSpeed * 0.35), 0.32 * sin(cyc));
    vec3 ro = vec3(0.85 * sin(cyc), 0.55 * cos(cyc), -2.45 + 0.35 * sin(TIME * uSpeed));
    vec3 rd = normalize(camRot * vec3(uv, 1.35));

    float t = 0.0;
    float trap = 1.0;
    float minTrap = 1.0;
    int hitStep = 0;

    for (int i = 0; i < MAX_STEPS; i++) {
        vec3 p = ro + rd * t;
        float d = sdMandelbox(p, foldScale, trap);
        minTrap = min(minTrap, trap);
        if (d < 0.0025 || t > 8.5) {
            hitStep = i;
            break;
        }
        t += d * 0.72;
        hitStep = i;
    }

    float stepGlow = float(hitStep) / float(MAX_STEPS);
    float orbitNorm = clamp(minTrap * 1.4, 0.0, 1.0);
    vec3 indigo = vec3(0.06, 0.08, 0.32);
    vec3 cyan = vec3(0.10, 0.85, 0.98);
    vec3 magenta = vec3(0.92, 0.18, 0.78);

    vec3 surfCol = mix(indigo, cyan, smoothstep(0.08, 0.65, orbitNorm + uOrbitTint * 0.25));
    surfCol = mix(surfCol, magenta, pow(stepGlow, 1.5) * (0.75 + high * 0.7));
    float ao = exp(-stepGlow * 2.2);
    float fog = exp(-t * 0.24);

    vec3 col = surfCol * (ao + stepGlow * uGlow * 0.95) * fog;
    col += wireCageOverlay(uv, camRot, t, cyc, high) * uWireframe * (0.5 + uGlow * 0.6);

    vec3 reinhard = (1.0 - exp(-col * 1.3));
    col = mix(acesApprox(col), reinhard, 0.2);
    float alpha = 1.0;
    gl_FragColor = vec4(col, alpha);
}
