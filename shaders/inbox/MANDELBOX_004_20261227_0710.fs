/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer4 / Main Visual] Raymarched Mandelbox KIFS fractal interior with orbit-trap coloring, dual Z-parallax interference planes, and RGB dispersion.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.35, "MIN": 1.6, "MAX": 3.1 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uOrbitTint", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
#define TAU 6.28318530718

float shapedFft(float x) {
    return pow(clamp(x, 0.0, 1.0), 2.5);
}

vec3 acesApprox(vec3 x) {
    return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}

mat2 rot2(float a) {
    float c = cos(a);
    float s = sin(a);
    return mat2(c, -s, s, c);
}

vec2 mapMandelbox(vec3 pos, float foldScale) {
    vec3 z = pos;
    float dr = 1.0;
    float orbitTrap = 1e4;

    const int KIFS_ITERS = 6;
    for (int i = 0; i < KIFS_ITERS; i++) {
        z = clamp(z, -1.0, 1.0) * 2.0 - z;
        float r2 = dot(z, z);
        orbitTrap = min(orbitTrap, sqrt(max(r2, 1e-6)));
        if (r2 < 0.25) {
            float temp = 4.0;
            z *= temp;
            dr *= temp;
        } else if (r2 < 1.0) {
            float temp = 1.0 / max(r2, 1e-5);
            z *= temp;
            dr *= temp;
        }
        z = foldScale * z + pos;
        dr = dr * abs(foldScale) + 1.0;
    }

    float d = length(z) / max(abs(dr), 1e-4);
    return vec2(d, orbitTrap);
}

vec3 calcNormal(vec3 p, float foldScale) {
    vec2 e = vec2(0.0025, -0.0025);
    return normalize(
        e.xyy * mapMandelbox(p + e.xyy, foldScale).x +
        e.yyx * mapMandelbox(p + e.yyx, foldScale).x +
        e.yxy * mapMandelbox(p + e.yxy, foldScale).x +
        e.xxx * mapMandelbox(p + e.xxx, foldScale).x
    );
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

    float bass = shapedFft(audioBass) * uAudioGain;
    float mid  = shapedFft(audioMed)  * uAudioGain;
    float high = shapedFft(audioHigh) * uAudioGain;

    float tLoop = TIME * (TAU / 8.0) * uSpeed;
    float foldScale = uScale + 0.14 * sin(tLoop) + 0.18 * mid;

    // Camera weaving smoothly inside Mandelbox interior
    vec3 ro = vec3(0.45 * sin(tLoop), 0.35 * cos(tLoop), -2.2 + 0.55 * sin(tLoop * 2.0) + 0.25 * bass);
    vec3 rd = normalize(vec3(uv, 1.25));
    rd.xy = rot2(0.25 * sin(tLoop)) * rd.xy;
    rd.xz = rot2(0.32 * cos(tLoop)) * rd.xz;

    float t = 0.0;
    float trap = 1.0;
    float glowAccum = 0.0;
    bool hit = false;

    const int MAX_STEPS = 42;
    for (int i = 0; i < MAX_STEPS; i++) {
        vec3 p = ro + rd * t;
        vec2 res = mapMandelbox(p, foldScale);
        float d = res.x;
        trap = min(trap, res.y);
        glowAccum += exp(-abs(d) * 32.0) * 0.045;
        if (d < 0.0022) {
            hit = true;
            break;
        }
        t += d * 0.72;
        if (t > 6.5) {
            break;
        }
    }

    vec3 indigo = vec3(0.06, 0.07, 0.28);
    vec3 elecCyan = vec3(0.08, 0.88, 1.0);
    vec3 magenta = vec3(0.96, 0.22, 0.78);

    vec3 col = indigo * 0.4;
    if (hit) {
        vec3 pHit = ro + rd * t;
        vec3 N = calcNormal(pHit, foldScale);
        vec3 L = normalize(vec3(0.6 * cos(tLoop), 0.8, -0.5));
        float diff = max(dot(N, L), 0.0);
        float fresnel = pow(clamp(1.0 - max(dot(N, -rd), 0.0), 0.0, 1.0), 3.0);

        float trapT = clamp(trap * (1.2 + uOrbitTint * 0.9), 0.0, 1.0);
        vec3 surfCol = mix(indigo, elecCyan, smoothstep(0.08, 0.58, trapT));
        surfCol = mix(surfCol, magenta, smoothstep(0.5, 0.95, trapT) * (0.6 + 0.4 * uOrbitTint));

        col = surfCol * (0.28 + 1.15 * diff) + magenta * fresnel * (0.7 + 0.8 * high);
    }

    // Dual-layer Z-parallax optical interference planes with 3-wavelength RGB dispersion
    float disp = uDispersion * (0.5 + 0.8 * high);
    vec2 pLayerA = uv * 5.2 + vec2(sin(tLoop), cos(tLoop)) * 0.35;
    vec2 pLayerB = uv * 8.4 - vec2(cos(tLoop * 2.0), sin(tLoop)) * 0.45;
    vec3 dispOff = vec3(-0.08 * disp, 0.0, 0.08 * disp);
    vec3 interA = pow(clamp(0.5 + 0.5 * cos(length(pLayerA) * 3.0 + dispOff * 12.0 - tLoop * 2.0), 0.0, 1.0), vec3(6.0));
    vec3 interB = pow(clamp(0.5 + 0.5 * sin(dot(pLayerB, vec2(0.7, 0.7)) * 2.2 + dispOff * 10.0 + tLoop), 0.0, 1.0), vec3(6.0));
    vec3 parallaxPlane = (interA * 0.35 + interB * 0.25) * mix(elecCyan, magenta, 0.5 + 0.5 * sin(tLoop)) * (0.35 + 0.75 * bass);

    float fog = exp(-t * 0.38);
    col = mix(vec3(0.015, 0.02, 0.06), col, fog) + elecCyan * glowAccum * uGlow * (1.0 + bass);
    col += parallaxPlane * (0.4 + 0.6 * uGlow);

    col = acesApprox(col * 1.25);
    col = (1.0 - exp(-col * 1.3));
    float alpha = 1.0;
    gl_FragColor = vec4(col, alpha);
}
