/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "CHLADNI [Layer3 / Blend: Add or Screen] - 3D perspective-projected Chladni standing-wave resonance filaments with rotating camera matrix, depth-attenuated rails, and vertex dwell hotspots.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uModeN", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 12.0 },
    { "NAME": "uModeM", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 12.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.005, "MAX": 0.1 },
    { "NAME": "uAudioSub", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
const float PI = 3.14159265359;
const float TAU = 6.28318530718;
const int RAILS = 16;

mat3 chladniCamMatrix(float yaw, float pitch, float roll) {
    float cy = cos(yaw), sy = sin(yaw);
    float cp = cos(pitch), sp = sin(pitch);
    float cr = cos(roll), sr = sin(roll);
    mat3 mY = mat3(cy, 0.0, sy, 0.0, 1.0, 0.0, -sy, 0.0, cy);
    mat3 mP = mat3(1.0, 0.0, 0.0, 0.0, cp, -sp, 0.0, sp, cp);
    mat3 mR = mat3(cr, -sr, 0.0, sr, cr, 0.0, 0.0, 0.0, 1.0);
    return mY * mP * mR;
}

vec3 chladniEvalAndGrad(vec2 p, float n, float m, float aCoef, float bCoef) {
    float nx = n * PI * p.x;
    float my = m * PI * p.y;
    float mx = m * PI * p.x;
    float ny = n * PI * p.y;

    float f = aCoef * sin(nx) * sin(my) + bCoef * sin(mx) * sin(ny);
    float dfdx = aCoef * n * PI * cos(nx) * sin(my) + bCoef * m * PI * cos(mx) * sin(ny);
    float dfdy = aCoef * m * PI * sin(nx) * cos(my) + bCoef * n * PI * sin(mx) * cos(ny);
    return vec3(f, dfdx, dfdy);
}

vec3 project3DPoint(vec3 w, mat3 camRot, float camDist) {
    vec3 r = camRot * w;
    float den = max(camDist - r.z, 0.35);
    return vec3(r.xy / den * 1.65, 1.0 / den);
}

float lineSegDist(vec2 p, vec2 a, vec2 b) {
    vec2 pa = p - a;
    vec2 ba = b - a;
    float h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-5), 0.0, 1.0);
    return length(pa - ba * h);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t8 = fract(TIME / 8.0);
    float tau8 = t8 * TAU;

    float sub = pow(clamp(max(uAudioSub, audioBass), 0.0, 1.0), 2.5);
    float morph = 0.5 + 0.5 * sin(tau8 * max(0.5, floor(uSpeed + 0.5)));

    float yaw = tau8 * 0.5 + 0.3 * sin(tau8);
    float pitch = 0.62 + 0.18 * cos(tau8 * 2.0);
    float roll = 0.25 * sin(tau8);
    mat3 camRot = chladniCamMatrix(yaw, pitch, roll);

    vec3 rayOrigin = vec3(0.0, 0.0, -2.25);
    vec3 rayDir = normalize(vec3(uv, 1.65));
    vec3 invOrigin = transpose(camRot) * rayOrigin;
    vec3 invDir = transpose(camRot) * rayDir;

    float hitT = -invOrigin.z / (abs(invDir.z) < 0.04 ? sign(invDir.z) * 0.04 : invDir.z);
    vec3 hitPos = invOrigin + invDir * hitT;
    vec2 plateUV = hitPos.xy / max(uScale * 0.62, 0.2);

    float nMode = mix(uModeN, uModeN + 1.0, morph);
    float mMode = mix(uModeM, max(1.0, uModeM - 1.0), morph);
    float aCoef = cos(tau8 * 0.5 + sub * 1.4);
    float bCoef = sin(tau8 * 0.5 - sub * 1.4);

    vec3 fg = chladniEvalAndGrad(plateUV, nMode, mMode, aCoef, bCoef);
    float gradLen = max(length(fg.yz), 0.0001);
    float isoDist = abs(fg.x) / gradLen;

    float plateMask = smoothstep(1.08, 0.85, max(abs(plateUV.x), abs(plateUV.y))) * step(0.0, hitT);
    float depthAtt = clamp(2.1 / max(hitT, 0.6), 0.25, 1.25);

    float filamentCore = smoothstep(uLineWidth * 1.15, uLineWidth * 0.2, isoDist);
    float filamentHalo = exp(-isoDist / max(uLineWidth * 1.6, 0.004)) * 0.55;

    vec3 colCyan = vec3(0.08, 0.88, 1.0);
    vec3 colGold = vec3(1.0, 0.72, 0.24);
    vec3 colViolet = vec3(0.62, 0.3, 1.0);
    vec3 resCol = mix(colCyan, colViolet, smoothstep(-1.0, 1.0, plateUV.x));
    resCol = mix(resCol, colGold, clamp(sub * 0.85, 0.0, 1.0));

    vec3 col = resCol * (filamentCore + filamentHalo) * plateMask * depthAtt;

    float halfB = 0.62 * uScale;
    for (int i = 0; i < RAILS; i++) {
        float fi = float(i);
        float frac0 = (fi / float(RAILS)) * 2.0 - 1.0;
        float frac1 = ((fi + 1.0) / float(RAILS)) * 2.0 - 1.0;
        float z0 = 0.06 * sin(frac0 * PI * nMode + tau8);
        float z1 = 0.06 * sin(frac1 * PI * nMode + tau8);

        vec3 r0 = project3DPoint(vec3(frac0 * halfB, halfB, z0), camRot, 2.25);
        vec3 r1 = project3DPoint(vec3(frac1 * halfB, halfB, z1), camRot, 2.25);
        vec3 r2 = project3DPoint(vec3(frac0 * halfB, -halfB, -z0), camRot, 2.25);
        vec3 r3 = project3DPoint(vec3(frac1 * halfB, -halfB, -z1), camRot, 2.25);

        float dTop = lineSegDist(uv, r0.xy, r1.xy);
        float dBot = lineSegDist(uv, r2.xy, r3.xy);
        float railGlow = (exp(-dTop * 58.0) * r0.z + exp(-dBot * 58.0) * r2.z) * 0.65;
        float vertexHotspot = exp(-min(length(uv - r0.xy), length(uv - r2.xy)) * 46.0) * (0.45 + 1.1 * sub);

        col += colCyan * railGlow * (0.4 + 0.6 * sub);
        col += vec3(1.0, 0.85, 0.65) * vertexHotspot * 0.45;
    }

    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
