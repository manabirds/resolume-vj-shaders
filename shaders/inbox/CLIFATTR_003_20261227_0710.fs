/*{
    "ISFVSN": "2.0",
    "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Analytical Clifford strange attractor density filaments with 2.5D SDF normals, orbiting point light, Fresnel rims, and metallic speculars.",
    "INPUTS": [
        { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.5 },
        { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.8, "MIN": 0.6, "MAX": 3.5 },
        { "NAME": "uParamA", "TYPE": "float", "DEFAULT": 1.7, "MIN": -2.5, "MAX": 2.5 },
        { "NAME": "uParamB", "TYPE": "float", "DEFAULT": 1.5, "MIN": -2.5, "MAX": 2.5 },
        { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
        { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 }
    ]
}*/
const int ITER = 14;

vec2 rot2D(vec2 p, float ang) {
    float c = cos(ang);
    float s = sin(ang);
    return vec2(c * p.x - s * p.y, s * p.x + c * p.y);
}

vec2 evalCliffordField(vec2 pos, float a, float b, float c, float d) {
    vec2 p = pos;
    float density = 0.0;
    float minTrap = 1e4;
    for (int i = 0; i < ITER; i++) {
        vec2 nextP = vec2(
            sin(a * p.y) + c * cos(a * p.x),
            sin(b * p.x) + d * cos(b * p.y)
        );
        float stepDist = length(nextP - p);
        float radialTrap = abs(length(nextP) - 1.15);
        minTrap = min(minTrap, radialTrap + stepDist * 0.22);
        density += exp(-stepDist * 2.4 - radialTrap * 1.8);
        p = nextP;
    }
    return vec2(density / float(ITER), minTrap);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopAngle = TIME * 0.78539816;
    float flowTime = TIME * uSpeed;

    float bass = pow(clamp(audioBass, 0.0, 1.0), 2.5) * uAudioGain;
    float med = pow(clamp(audioMed, 0.0, 1.0), 2.5) * uAudioGain;
    float high = pow(clamp(audioHigh, 0.0, 1.0), 2.5) * uAudioGain;

    vec2 q = rot2D(uv * uScale, 0.25 * sin(loopAngle * 0.5) + med * 0.45);
    float a = uParamA + 0.18 * sin(loopAngle + flowTime * 0.35) + bass * 0.14;
    float b = uParamB + 0.16 * cos(loopAngle - flowTime * 0.28);
    float c = 0.85 + 0.25 * sin(loopAngle * 2.0 + flowTime * 0.2);
    float d = 0.72 + 0.22 * cos(loopAngle + flowTime * 0.25);

    vec2 centerSample = evalCliffordField(q, a, b, c, d);
    float eps = 0.0045;
    float hx = evalCliffordField(q + vec2(eps, 0.0), a, b, c, d).x;
    float hy = evalCliffordField(q + vec2(0.0, eps), a, b, c, d).x;

    vec3 surfNormal = normalize(vec3((centerSample.x - hx) * 28.0, (centerSample.x - hy) * 28.0, 1.0));
    vec3 viewDir = normalize(vec3(-uv * 0.35, 1.0));
    vec3 lightPos = vec3(cos(loopAngle + flowTime * 0.4) * 1.35, sin(loopAngle + flowTime * 0.4) * 1.35, 1.05);
    vec3 lightDir = normalize(lightPos - vec3(uv, centerSample.x * 0.2));
    vec3 halfVec = normalize(lightDir + viewDir);

    float diff = max(dot(surfNormal, lightDir), 0.0);
    float spec = pow(max(dot(surfNormal, halfVec), 0.0), 42.0);
    float fresnel = pow(1.0 - max(dot(surfNormal, viewDir), 0.0), 3.2);

    float fw = max(fwidth(centerSample.y), 1e-4);
    float filament = smoothstep(0.42 + fw * 2.0, 0.08, centerSample.y) * centerSample.x;
    float caustic = pow(clamp(centerSample.x * 1.65, 0.0, 1.5), 1.6) * (0.75 + high * 1.4);

    vec3 deepTone = vec3(0.06, 0.22, 0.72);
    vec3 midTone = vec3(0.12, 0.85, 0.96);
    vec3 hotTone = vec3(1.0, 0.88, 0.65);

    vec3 baseCol = mix(deepTone, midTone, clamp(centerSample.x * 2.2, 0.0, 1.0));
    baseCol = mix(baseCol, hotTone, clamp(caustic * 0.7 + spec, 0.0, 1.0));

    vec3 col = baseCol * (filament * (0.65 + diff * 0.9 + bass * 0.8) + caustic * 0.45);
    col += vec3(0.35, 0.85, 1.0) * fresnel * filament * 0.95;
    col += vec3(1.0, 0.94, 0.84) * spec * filament * (1.1 + high * 0.8);
    col *= (0.45 + uGlow * 0.85);
    col *= smoothstep(1.35, 0.35, length(uv));

    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
