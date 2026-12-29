/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Clifford strange attractor orbital density filaments with kaleidoscopic N-fold angular sector folding and clean center logo safe zone",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.8, "MIN": 0.6, "MAX": 3.5 },
    { "NAME": "uParamA", "TYPE": "float", "DEFAULT": 1.7, "MIN": -2.5, "MAX": 2.5 },
    { "NAME": "uParamB", "TYPE": "float", "DEFAULT": 1.5, "MIN": -2.5, "MAX": 2.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.35, "MAX": 0.72 },
    { "NAME": "uFoldCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0 }
  ]
}*/
const float PI = 3.14159265359;
const float TAU = 6.28318530718;
const int ITER = 14;

vec2 foldKaleidoSector(vec2 uv, float folds, float twistAngle) {
    float r = length(uv);
    float theta = atan(uv.y, uv.x) + twistAngle;
    float sector = TAU / max(folds, 3.0);
    theta = mod(theta, sector);
    theta = abs(theta - 0.5 * sector);
    return vec2(cos(theta), sin(theta)) * r;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

    float bass = pow(clamp(audioBass, 0.0, 1.0), 2.5) * uAudioGain;
    float med = pow(clamp(audioMed, 0.0, 1.0), 2.5) * uAudioGain;
    float high = pow(clamp(audioHigh, 0.0, 1.0), 2.5) * uAudioGain;

    float loopAngle = (TIME / 8.0) * TAU;
    float twist = TIME * uSpeed * 0.25 + med * 0.65;
    float folds = floor(uFoldCount + 0.5);

    vec2 folded = foldKaleidoSector(uv, folds, twist);
    float rRaw = length(uv);
    float safeMask = smoothstep(uCenterGap - 0.025, uCenterGap + 0.055, rRaw);

    vec2 p = (folded - vec2(uCenterGap * 0.65, 0.0)) * uScale;
    float a = uParamA + 0.22 * sin(loopAngle + TIME * uSpeed * 0.3);
    float b = uParamB + 0.24 * cos(loopAngle - TIME * uSpeed * 0.25);
    float c = -1.15 + 0.18 * sin(loopAngle * 2.0) + 0.22 * bass;
    float d = 0.85 + 0.20 * cos(loopAngle + med * 1.2);

    float minTrap = 1e5;
    float accDensity = 0.0;
    float accCaustic = 0.0;
    vec2 prevP = p;

    for (int i = 0; i < ITER; i++) {
        vec2 nextP = vec2(
            sin(a * p.y) + c * cos(a * p.x),
            sin(b * p.x) + d * cos(b * p.y)
        );
        float stepLen = length(nextP - p);
        float lineTrap = abs(nextP.x - prevP.y) * 0.55 + abs(dot(nextP, vec2(0.7071, -0.7071))) * 0.35;
        minTrap = min(minTrap, lineTrap);

        float weight = exp(-float(i) * 0.14);
        accDensity += exp(-lineTrap * (8.5 - 2.5 * bass)) * weight;
        accCaustic += exp(-abs(stepLen - 1.15) * 12.0) * weight;

        prevP = p;
        p = nextP;
    }

    float aa = max(fwidth(minTrap), 0.0025);
    float crispFilament = 1.0 - smoothstep(0.012, 0.012 + aa * 2.0, minTrap);
    float softBody = clamp(accDensity * 0.32, 0.0, 2.5);
    float causticSpark = pow(clamp(accCaustic * 0.28, 0.0, 1.0), 2.4) * (0.4 + 1.6 * high);

    vec3 colInner = vec3(0.92, 0.98, 1.0);
    vec3 colMid = vec3(0.10, 0.85, 0.96);
    vec3 colOuter = vec3(0.68, 0.22, 0.98);

    float radialBand = clamp((rRaw - uCenterGap) * 1.6, 0.0, 1.0);
    vec3 grad = mix(colMid, colOuter, radialBand);
    grad = mix(grad, colInner, clamp(crispFilament * 0.85 + causticSpark * 0.6, 0.0, 1.0));

    vec3 col = grad * (softBody * (0.65 + 0.9 * uGlow) + crispFilament * 1.15 + causticSpark);
    col *= (1.0 + 0.9 * bass) * safeMask;

    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
