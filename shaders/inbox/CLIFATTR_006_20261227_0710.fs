/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Clifford strange attractor analytical orbit-trap filaments mapped onto hyperbolic circle-inversion curved geodesic arcs",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.8, "MIN": 0.6, "MAX": 3.5 },
    { "NAME": "uParamA", "TYPE": "float", "DEFAULT": 1.7, "MIN": -2.5, "MAX": 2.5 },
    { "NAME": "uParamB", "TYPE": "float", "DEFAULT": 1.5, "MIN": -2.5, "MAX": 2.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

    float bass = pow(clamp(audioBass, 0.0, 1.0), 2.5) * uAudioGain;
    float med  = pow(clamp(audioMed, 0.0, 1.0), 2.5) * uAudioGain;
    float high = pow(clamp(audioHigh, 0.0, 1.0), 2.5) * uAudioGain;

    float cyc = 6.28318530718 * fract(TIME / 8.0);
    float gate = smoothstep(0.0, 0.05, uSpeed);
    float rotAng = 0.35 * sin(cyc) * uSpeed + med * 1.1;
    float cs = cos(rotAng);
    float sn = sin(rotAng);
    vec2 ruv = mat2(cs, -sn, sn, cs) * uv;

    float invR2 = max(dot(ruv, ruv), 1e-5);
    float perimDist = abs(length(ruv) - 0.78);
    float perimShimmer = exp(-perimDist * 22.0) * (0.4 + 0.6 * sin(atan(ruv.y, ruv.x) * 8.0 + cyc * gate));

    vec2 q = ruv;
    if (invR2 > 0.68) {
        q = q / invR2;
    }
    vec2 arcCenter = vec2(0.45 * cos(cyc * gate), 0.45 * sin(cyc * gate));
    vec2 dq = q - arcCenter;
    float arcD2 = max(dot(dq, dq), 1e-5);
    q = mix(q, arcCenter + dq / arcD2 * 0.42, 0.35);

    vec2 p = q * uScale;
    float a = uParamA + 0.25 * sin(cyc) * uSpeed + 0.18 * bass;
    float b = uParamB + 0.22 * cos(cyc) * uSpeed;
    float c = -0.55 + 0.35 * sin(cyc + 1.2) * uSpeed;
    float d = -0.82 + 0.30 * cos(cyc * 2.0) * uSpeed;

    const int ITER = 14;
    float minTrap = 100.0;
    float densityAcc = 0.0;
    vec2 prevP = p;

    for (int i = 0; i < ITER; i++) {
        p = vec2(sin(a * p.y) + c * cos(a * p.x), sin(b * p.x) + d * cos(b * p.y));
        float stepDist = length(p - prevP);
        float geodesicTrap = abs(length(p) - 1.15);
        minTrap = min(minTrap, geodesicTrap);
        densityAcc += exp(-stepDist * 1.45) / (1.0 + float(i) * 0.18);
        prevP = p;
    }

    float fw = max(fwidth(minTrap), 0.002);
    float filament = exp(-minTrap / (fw * 2.2 + 0.045));
    float caustic = pow(clamp(densityAcc * 0.28, 0.0, 1.0), 1.8) * (1.0 + 1.4 * high);

    vec3 deepBlue = vec3(0.05, 0.25, 0.88);
    vec3 elecCyan = vec3(0.10, 0.92, 1.0);
    vec3 roseGold = vec3(1.0, 0.36, 0.65);

    vec3 filCol = mix(deepBlue, elecCyan, clamp(densityAcc * 0.35, 0.0, 1.0));
    filCol = mix(filCol, roseGold, clamp(caustic * 0.8, 0.0, 1.0));

    float surge = uGlow * (0.75 + 1.15 * bass);
    vec3 col = filCol * (filament * 1.2 + caustic * 0.85) * surge;
    col += vec3(0.45, 0.78, 1.0) * max(perimShimmer, 0.0) * (0.35 + 0.65 * high);

    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
