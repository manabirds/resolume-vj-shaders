/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Stepped concentric Fresnel optical lighthouse lens rings with 3D perspective wireframe rails, rotating camera matrix, chromatic dispersion rims, and open center logo safe zone.",
  "INPUTS": [
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.35, "MAX": 0.72 },
    { "NAME": "uRingDensity", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 28.0 },
    { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uSweepSpeed", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
#define PI 3.14159265359
#define TAU 6.28318530718

float shapedFft(float v) {
    return pow(clamp(v, 0.0, 1.0), 2.5);
}

mat2 rot2(float a) {
    float c = cos(a);
    float s = sin(a);
    return mat2(c, -s, s, c);
}

float segDist(vec2 p, vec2 a, vec2 b) {
    vec2 pa = p - a;
    vec2 ba = b - a;
    float h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-5), 0.0, 1.0);
    return length(pa - ba * h);
}

vec2 camProject(vec3 p, float tCam, out float depthAtten) {
    p.xz = rot2(tCam * 0.5) * p.xz;
    p.yz = rot2(0.45 + 0.18 * sin(tCam)) * p.yz;
    float zDiv = max(2.4 - p.z, 0.45);
    depthAtten = clamp(1.7 / zDiv, 0.25, 1.4);
    return p.xy * depthAtten * 1.15;
}

vec3 acesApprox(vec3 x) {
    x *= 0.65;
    return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}

float layer3Alpha(inout vec3 col) {
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    return clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

    float bass = shapedFft(audioBass) * uAudioGain;
    float med = shapedFft(audioMed) * uAudioGain;
    float high = shapedFft(audioHigh) * uAudioGain;

    float t8 = fract(TIME * 0.125) * TAU;
    float sweepT = t8 + TIME * uSweepSpeed * 0.5;
    float entropy = fract(sin(dot(RENDERSIZE.xy, vec2(37.1, 91.7)) + uRingDensity * 0.73) * 19453.21);

    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    float gap = max(uCenterGap, 0.35);
    float safeMask = smoothstep(gap, gap + 0.045, r);
    float outerFade = 1.0 - smoothstep(0.76, 1.02, r);

    float dispAmt = uDispersion * (0.014 + 0.024 * high);
    float ringScale = uRingDensity * (1.0 + 0.15 * bass);

    float phaseR = (r + dispAmt - gap) * ringScale;
    float phaseG = (r - gap) * ringScale;
    float phaseB = (r - dispAmt - gap) * ringScale;

    float sawR = fract(phaseR);
    float sawG = fract(phaseG);
    float sawB = fract(phaseB);

    float fw = max(fwidth(phaseG), 1e-4);
    float rimR = exp(-abs(sawR - 0.88) / max(fw * 0.25, 0.035));
    float rimG = exp(-abs(sawG - 0.88) / max(fw * 0.25, 0.035));
    float rimB = exp(-abs(sawB - 0.88) / max(fw * 0.25, 0.035));

    float asymm = 0.55 + 0.35 * entropy;
    float prismBand = smoothstep(0.1, asymm, sawG) * (1.0 - smoothstep(0.86, 0.99, sawG));
    float notchGate = 0.55 + 0.45 * smoothstep(-0.2, 0.6, cos(theta * (4.0 + floor(entropy * 4.0)) - sweepT));
    float beamArc = pow(0.5 + 0.5 * cos(theta * 2.0 - sweepT * 1.5 - med * 2.2), 4.0);

    vec3 fresnelCol = vec3(rimR, rimG, rimB) * (0.65 + uGlow * 0.7) * (0.45 + 0.85 * beamArc);
    fresnelCol += vec3(0.18, 0.72, 1.0) * prismBand * notchGate * (0.35 + 0.55 * bass);

    vec3 wireAccum = vec3(0.0);
    float aa = max(fwidth(uv.x) + fwidth(uv.y), 0.0022);
    const int RAILS = 12;
    for (int i = 0; i < RAILS; i++) {
        float fi = float(i);
        float a0 = (fi / float(RAILS)) * TAU + sweepT * 0.35;
        float a1 = ((fi + 1.0) / float(RAILS)) * TAU + sweepT * 0.35;

        float rIn = gap + 0.08;
        float rOut = 0.78 + 0.06 * bass;
        float zStep = 0.14 * sin(fi * 1.7 + t8);

        float d0, d1;
        vec2 p0 = camProject(vec3(cos(a0) * rIn, sin(a0) * rIn, zStep), t8, d0);
        vec2 p1 = camProject(vec3(cos(a0) * rOut, sin(a0) * rOut, -zStep), t8, d1);
        vec2 p2 = camProject(vec3(cos(a1) * rOut, sin(a1) * rOut, -zStep), t8, d1);

        float dSeg = min(segDist(uv, p0, p1), segDist(uv, p1, p2));
        float rail = exp(-dSeg / (0.009 + aa)) * (0.45 + 0.55 * uGlow);
        float dwell = exp(-length(uv - p1) * 28.0) * (0.4 + 1.1 * high);

        wireAccum += (vec3(0.35, 0.86, 1.0) * rail + vec3(1.0, 0.84, 0.45) * dwell) * 0.5 * (d0 + d1);
    }

    vec3 col = (fresnelCol + wireAccum * 0.35) * safeMask * outerFade;
    col = acesApprox(col * 1.3);
    col = (1.0 - exp(-col * 1.3));

    float alpha = layer3Alpha(col);
    gl_FragColor = vec4(col, alpha);
}
