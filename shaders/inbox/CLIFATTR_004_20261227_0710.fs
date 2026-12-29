/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Clifford strange attractor analytical density filaments with 3D perspective wireframe rails, rotating camera matrix, and vertex dwell hotspots.",
  "CATEGORIES": ["Generator"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.8, "MIN": 0.6, "MAX": 3.5 },
    { "NAME": "uParamA", "TYPE": "float", "DEFAULT": 1.7, "MIN": -2.5, "MAX": 2.5 },
    { "NAME": "uParamB", "TYPE": "float", "DEFAULT": 1.5, "MIN": -2.5, "MAX": 2.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uCamOrbit", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
float sdSeg(vec2 p, vec2 a, vec2 b) {
    vec2 pa = p - a;
    vec2 ba = b - a;
    float h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-5), 0.0, 1.0);
    return length(pa - ba * h);
}

mat3 rotCamera(float yaw, float pitch) {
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

vec2 project3D(vec3 p3, out float invZ) {
    float zCam = max(2.6 - p3.z, 0.45);
    invZ = 1.0 / zCam;
    return p3.xy * (2.1 * invZ);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

    float bass = pow(clamp(audioBass, 0.0, 1.0), 2.5) * uAudioGain;
    float mid  = pow(clamp(audioMed, 0.0, 1.0), 2.5) * uAudioGain;
    float high = pow(clamp(audioHigh, 0.0, 1.0), 2.5) * uAudioGain;

    float t8 = TIME * (6.28318530718 / 8.0);
    float yaw = t8 * 1.0 + TIME * uCamOrbit * 0.35 + mid * 1.4;
    float pitch = 0.42 * sin(t8) + 0.25 * cos(TIME * uSpeed * 0.5);
    mat3 cam = rotCamera(yaw, pitch);

    float a = uParamA + 0.18 * sin(t8);
    float b = uParamB + 0.16 * cos(t8);
    float c = -0.65 + 0.22 * sin(t8 * 2.0 + mid);
    float d = 1.25 + 0.2 * cos(t8 + bass * 0.6);

    vec2 p = uv * uScale;
    vec2 p0 = p;
    vec2 traj = vec2(0.35, -0.25);

    const int ITER = 14;
    float trapDist = 10.0;
    float filamentSum = 0.0;
    float railGlow = 0.0;
    float dwellGlow = 0.0;

    for (int i = 0; i < ITER; i++) {
        p = vec2(sin(a * p.y) + c * cos(a * p.x), sin(b * p.x) + d * cos(b * p.y));
        float dAxis = min(abs(p.x - p0.x * 0.35), abs(length(p) - 1.15));
        trapDist = min(trapDist, dAxis);
        float fw = max(fwidth(dAxis), 1e-4);
        filamentSum += exp(-dAxis * (4.2 - bass * 1.2)) * (1.0 - smoothstep(0.0, 12.0 * fw, dAxis) * 0.4);

        vec2 trajNext = vec2(sin(a * traj.y) + c * cos(a * traj.x), sin(b * traj.x) + d * cos(b * traj.y));
        vec3 v0 = cam * vec3(traj * 0.52, sin(a * traj.x - b * traj.y) * 0.42);
        vec3 v1 = cam * vec3(trajNext * 0.52, sin(a * trajNext.x - b * trajNext.y) * 0.42);

        float invZ0;
        float invZ1;
        vec2 s0 = project3D(v0, invZ0);
        vec2 s1 = project3D(v1, invZ1);
        float depthAtten = 0.5 * (invZ0 + invZ1);

        float dRail = sdSeg(uv, s0, s1);
        float rf = max(fwidth(dRail), 1e-4);
        float railLine = 1.0 - smoothstep(0.0, 2.0 * rf, dRail);
        railGlow += (railLine * 0.9 + exp(-dRail * 42.0) * 0.35) * depthAtten;

        float dVert = length(uv - s1);
        dwellGlow += exp(-dVert * 32.0) * invZ1 * (0.5 + high * 1.4);
        traj = trajNext;
    }

    float caustics = pow(clamp(filamentSum / 5.5, 0.0, 1.0), 1.65) * (1.0 + bass * 1.35);
    float trapLine = 1.0 - smoothstep(0.0, max(fwidth(trapDist), 1e-4) * 3.0, trapDist);

    vec3 colA = vec3(0.08, 0.42, 0.95);
    vec3 colB = vec3(0.22, 0.95, 1.0);
    vec3 colC = vec3(1.0, 0.35, 0.78);

    vec3 col = mix(colA, colB, clamp(caustics * 1.2, 0.0, 1.0)) * (caustics + trapLine * 0.35) * uGlow;
    col += mix(colB, colC, clamp(railGlow * 0.4, 0.0, 1.0)) * railGlow * 0.55 * uGlow;
    col += vec3(1.0, 0.92, 0.85) * dwellGlow * 0.75 * uGlow;

    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
