/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Analytical Clifford/De Jong strange attractor density filaments with bilateral mirror architectural framing and vertical edge sweeps [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.8, "MIN": 0.6, "MAX": 3.5 },
    { "NAME": "uParamA", "TYPE": "float", "DEFAULT": 1.7, "MIN": -2.5, "MAX": 2.5 },
    { "NAME": "uParamB", "TYPE": "float", "DEFAULT": 1.5, "MIN": -2.5, "MAX": 2.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uArchDensity", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 10.0 }
  ]
}*/
float audioShape(float v) {
    return pow(clamp(v, 0.0, 1.0), 2.5);
}

vec2 cliffordStep(vec2 p, float a, float b, float c, float d) {
    return vec2(sin(a * p.y) + c * cos(a * p.x), sin(b * p.x) + d * cos(b * p.y));
}

vec3 filamentColor(float t, float pulse) {
    vec3 deep = vec3(0.10, 0.28, 0.95);
    vec3 mid  = vec3(0.05, 0.92, 0.88);
    vec3 hot  = vec3(1.0, 0.36, 0.78);
    vec3 base = mix(deep, mid, smoothstep(0.0, 0.55, t));
    return mix(base, hot, smoothstep(0.5, 1.0, t)) * (0.85 + 0.65 * pulse);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

    float cyc = (uSpeed <= 0.001) ? 0.0 : max(1.0, floor(uSpeed * 4.0 + 0.5));
    float loopPhase = fract(TIME / 8.0) * 6.28318530718 * cyc;

    float bass = audioShape(audioBass) * uAudioGain;
    float med  = audioShape(audioMed) * uAudioGain;
    float high = audioShape(audioHigh) * uAudioGain;

    vec2 symUV = vec2(abs(uv.x), uv.y);
    float archRadius = length(symUV - vec2(0.0, -0.22));
    float archQuant = floor(archRadius * uArchDensity) / max(uArchDensity, 1.0);
    float archPhase = fract(archRadius * uArchDensity);
    float archBorder = abs(archPhase - 0.5);
    float fwArch = max(fwidth(archBorder), 0.002);
    float archRib = 1.0 - smoothstep(0.015, 0.015 + fwArch * 1.8, archBorder);

    float sweepY = sin(loopPhase) * 0.48;
    float edgeSweep = exp(-abs(symUV.y - sweepY) * 8.5) * smoothstep(0.18, 0.65, symUV.x);

    float flowRot = 0.25 * sin(loopPhase) + 0.35 * med;
    mat2 R = mat2(cos(flowRot), -sin(flowRot), sin(flowRot), cos(flowRot));
    vec2 p = R * (symUV * uScale) + 0.06 * vec2(archQuant, sin(archQuant * 6.2831853));

    float a = uParamA + 0.18 * sin(loopPhase) + 0.12 * bass;
    float b = uParamB + 0.16 * cos(loopPhase) - 0.10 * med;
    float c = -1.15 + 0.22 * cos(loopPhase + 1.0);
    float d = 1.35 + 0.20 * sin(loopPhase - 0.7);

    const int ITER = 14;
    float trapMin = 10.0;
    float density = 0.0;
    float caustic = 0.0;

    for (int i = 0; i < ITER; i++) {
        p = cliffordStep(p, a, b, c, d);
        float dAxis = min(abs(p.x), abs(p.y));
        float dRing = abs(length(p) - 1.15);
        float orbitDist = min(dAxis, dRing);
        trapMin = min(trapMin, orbitDist);
        float fwOrb = max(fwidth(orbitDist), 0.003);
        float sharpLine = 1.0 - smoothstep(0.01, 0.01 + fwOrb * 2.2, orbitDist);
        float expGlow = exp(-orbitDist * 7.5);
        float weight = 1.0 - float(i) / float(ITER);
        density += (sharpLine * 0.55 + expGlow * 0.28) * weight;
        caustic += pow(expGlow, 2.2) * weight;
    }

    float surge = 1.0 + 0.85 * bass;
    float archFrame = archRib * 0.45 * smoothstep(0.15, 0.9, archRadius);
    vec3 col = filamentColor(clamp(density * 0.28, 0.0, 1.0), edgeSweep) * density * 0.36 * uGlow * surge;
    col += vec3(0.85, 0.95, 1.0) * caustic * 0.25 * (0.5 + 1.4 * high);
    col += vec3(0.25, 0.85, 1.0) * (archFrame + edgeSweep * 0.75 * (0.6 + high));

    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
