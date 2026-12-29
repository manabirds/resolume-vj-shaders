/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Continuous Hilbert space-filling fractal curve with 3D perspective camera projection, depth-attenuated rails, and traveling pulses.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 2.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uOrder", "TYPE": "float", "DEFAULT": 4.0, "MIN": 3.0, "MAX": 5.0 },
    { "NAME": "uPulseCount", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 10.0 },
    { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.08, "MIN": 0.02, "MAX": 0.25 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
#define TAU 6.28318530718

float sdSeg2(vec2 p, vec2 a, vec2 b) {
    vec2 pa = p - a;
    vec2 ba = b - a;
    float h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-5), 0.0, 1.0);
    return length(pa - ba * h);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

    float low  = pow(clamp(max(uAudioLow, audioBass), 0.0, 1.0), 2.5);
    float mid  = pow(clamp(max(uAudioMid, audioMed),  0.0, 1.0), 2.5);
    float high = pow(clamp(max(uAudioHigh, audioHigh), 0.0, 1.0), 2.5);

    float tLoop = TIME * (TAU / 8.0) * uSpeed;

    // 3D perspective projection onto tilted rotating fractal plane
    float yaw = 0.28 * sin(tLoop) + 0.35 * mid;
    float pitch = 0.36 + 0.14 * cos(tLoop);
    mat2 rYaw = mat2(cos(yaw), -sin(yaw), sin(yaw), cos(yaw));
    float cp = cos(pitch);
    float sp = sin(pitch);

    // Ray-plane intersection from camera (0, 0, -1.85) looking toward Z = 0
    vec3 ro = vec3(0.0, 0.0, -1.85);
    vec3 rd = normalize(vec3(uv, 1.35));
    vec3 nPlane = vec3(0.0, -sp, cp);
    float denom = dot(rd, nPlane);
    float tHit = dot(-ro, nPlane) / (abs(denom) > 0.05 ? denom : 0.05);
    vec3 hitPos = ro + rd * clamp(tHit, 0.4, 5.5);

    vec2 pPlane = vec2(hitPos.x, hitPos.y * cp + hitPos.z * sp);
    pPlane = rYaw * pPlane / max(uScale, 0.1);
    float depthAtten = clamp(2.1 / max(hitPos.z + 2.2, 0.6), 0.25, 1.25);

    // Bounds mask for [-1, 1]^2 Hilbert domain
    vec2 p = pPlane * 1.15;
    float domainMask = 1.0 - smoothstep(0.96, 1.02, max(abs(p.x), abs(p.y)));

    // Iterative non-recursive Hilbert space-filling curve mapping
    int order = int(clamp(floor(uOrder + 0.5), 3.0, 5.0));
    vec2 eIn = vec2(0.0, -1.0);
    vec2 eOut = vec2(0.0, -1.0);
    float idx = 0.0;
    float cellScale = 1.0;

    const int MAX_ORDER = 5;
    for (int i = 0; i < MAX_ORDER; i++) {
        if (i < order) {
            float q = 0.0;
            if (p.x < 0.0) {
                if (p.y < 0.0) {
                    q = 0.0;
                    p = (p + vec2(0.5, 0.5)) * 2.0;
                    p = p.yx;
                    eIn = eIn.yx;
                    eOut = vec2(1.0, 0.0);
                } else {
                    q = 1.0;
                    p = (p + vec2(0.5, -0.5)) * 2.0;
                    eIn = vec2(0.0, -1.0);
                    eOut = vec2(1.0, 0.0);
                }
            } else {
                if (p.y >= 0.0) {
                    q = 2.0;
                    p = (p - vec2(0.5, 0.5)) * 2.0;
                    eIn = vec2(-1.0, 0.0);
                    eOut = vec2(0.0, -1.0);
                } else {
                    q = 3.0;
                    p = (p - vec2(0.5, -0.5)) * 2.0;
                    p = -p.yx;
                    eIn = vec2(-1.0, 0.0);
                    eOut = -eOut.yx;
                }
            }
            idx = idx * 4.0 + q;
            cellScale *= 2.0;
        }
    }

    float totalCells = pow(4.0, float(order));
    float dPath = (idx + 0.5) / totalCells;

    // Exact leaf-cell distance to continuous Hilbert segments + 90-degree vertex dwell
    float dSeg = min(sdSeg2(p, vec2(0.0), eIn), sdSeg2(p, vec2(0.0), eOut));
    float fw = max(fwidth(p.x) + fwidth(p.y), 0.02);
    float halfW = uLineWidth * 1.35;
    float lineCore = 1.0 - smoothstep(halfW - fw * 0.6, halfW + fw * 0.6, dSeg);
    float lineGlow = exp(-dSeg * (4.5 - 1.5 * uGlow));

    float isCorner = 1.0 - abs(dot(eIn, eOut));
    float vertexDwell = exp(-length(p) * 3.8) * isCorner * (0.4 + 0.9 * high);

    // Traveling white-hot energy pulses along 1D Hilbert index dPath
    float pulsePhase = fract(dPath * uPulseCount - TIME * uSpeed * 0.45);
    float pulse = pow(smoothstep(0.0, 0.14, pulsePhase) * smoothstep(0.65, 0.08, pulsePhase), 2.0);
    pulse *= (1.0 + 1.8 * low);

    vec3 baseCol = mix(vec3(0.10, 0.14, 0.68), vec3(0.08, 0.88, 1.0), 0.5 + 0.5 * sin(dPath * TAU * 2.0 + tLoop));
    vec3 pulseCol = vec3(0.92, 0.98, 1.0);

    vec3 col = baseCol * (lineCore * 0.85 + lineGlow * 0.45 * uGlow)
             + pulseCol * (lineCore * pulse * 1.35 + vertexDwell * 0.9);
    col *= domainMask * depthAtten * (0.75 + 0.55 * uGlow);

    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    if (!uAlphaMode) {
        alpha = 1.0;
    }
    gl_FragColor = vec4(col, alpha);
}
