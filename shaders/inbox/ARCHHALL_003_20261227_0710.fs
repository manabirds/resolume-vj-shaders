/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Symmetrical futuristic neon light arch corridor over glossy wet mirror floor with 2.5D analytical normals and orbiting point light [Layer4 / Main Visual]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uArchSpacing", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.18, "MAX": 0.9 },
    { "NAME": "uReflectBlur", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uFogDensity", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
const float TAU = 6.28318530718;
const int ARCHES = 18;

float sdRoundedArch(vec2 p, vec2 size, float rad) {
    vec2 q = vec2(abs(p.x) - size.x + rad, p.y - size.y + rad);
    float dTop = length(max(q, 0.0)) + min(max(q.x, q.y), 0.0) - rad;
    float dSide = abs(p.x) - size.x;
    return (p.y > size.y - rad) ? dTop : max(dSide, p.y - size.y);
}

vec3 archNormal25D(vec2 p, vec2 size, float rad) {
    vec2 e = vec2(0.003, 0.0);
    float d0 = abs(sdRoundedArch(p, size, rad));
    float dx = abs(sdRoundedArch(p + e.xy, size, rad)) - d0;
    float dy = abs(sdRoundedArch(p + e.yx, size, rad)) - d0;
    return normalize(vec3(dx, dy, 0.025));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float lowShape = max(pow(clamp(uAudioLow, 0.0, 1.0), 2.5), pow(clamp(audioBass, 0.0, 1.0), 2.5));
    float midShape = max(pow(clamp(uAudioMid, 0.0, 1.0), 2.5), pow(clamp(audioMed, 0.0, 1.0), 2.5));
    float highShape = max(pow(clamp(uAudioHigh, 0.0, 1.0), 2.5), pow(clamp(audioHigh, 0.0, 1.0), 2.5));

    float cyc = TIME * (TAU / 8.0);
    float travel = TIME * uSpeed * 1.25;
    float floorY = -0.18;
    bool isFloor = (uv.y < floorY);

    vec2 viewUv = uv;
    float reflectAtten = 1.0;
    if (isFloor) {
        float depthFloor = clamp(0.18 / max(floorY - uv.y, 0.015), 0.2, 8.0);
        float ripple = sin(uv.x * 38.0 + depthFloor * 4.0 - cyc * 2.0) * cos(depthFloor * 6.0 + cyc);
        viewUv.y = floorY + (floorY - uv.y);
        viewUv.x += ripple * 0.016 * uReflectBlur * (1.0 + highShape * 0.8);
        reflectAtten = mix(0.68, 0.35, clamp(uReflectBlur, 0.0, 1.0)) * exp(-(floorY - uv.y) * 1.6);
    }

    vec3 lightPos = vec3(0.45 * cos(cyc), 0.28 + 0.18 * sin(cyc * 2.0), 1.4 + 0.5 * sin(cyc));
    vec3 col = mix(vec3(0.01, 0.02, 0.07), vec3(0.04, 0.08, 0.22), clamp(1.0 - abs(uv.y - floorY) * 1.4, 0.0, 1.0));
    float spacing = max(uArchSpacing, 0.12);
    float zScroll = fract(travel / spacing) * spacing;

    for (int i = 0; i < ARCHES; i++) {
        float z = 0.45 + float(i) * spacing - zScroll;
        if (z < 0.15) continue;

        float persp = 1.15 / z;
        vec2 p = (viewUv - vec2(0.0, floorY)) / max(persp * uScale, 0.04);
        vec2 archSize = vec2(0.55, 0.62);
        float dArch = abs(sdRoundedArch(p, archSize, 0.26));

        float aa = max(fwidth(dArch), 0.004);
        float tube = smoothstep(0.028 + aa, 0.002, dArch) + exp(-dArch * 28.0) * 0.42 * uGlow;

        vec3 nrm = archNormal25D(p, archSize, 0.26);
        vec3 surfPos = vec3(p.x, p.y, z);
        vec3 lDir = normalize(lightPos - surfPos);
        vec3 vDir = normalize(vec3(0.0, 0.0, -1.0));
        vec3 halfVec = normalize(lDir + vDir);

        float fresnel = pow(1.0 - max(dot(nrm, vDir), 0.0), 3.0);
        float spec = pow(max(dot(nrm, halfVec), 0.0), 24.0) * (0.4 + highShape * 1.1);

        float wavePulse = 0.5 + 0.5 * sin(z * 3.5 - cyc * 2.0);
        float archEnergy = 0.55 + lowShape * 1.35 * wavePulse + midShape * 0.95 * (1.0 - wavePulse);
        float fog = exp(-z * uFogDensity * 0.36);

        vec3 neonCol = mix(vec3(0.06, 0.85, 1.0), vec3(0.88, 0.20, 0.95), 0.5 + 0.5 * sin(z * 0.9 + cyc));
        neonCol = mix(neonCol, vec3(0.15, 0.35, 1.0), 0.35 * cos(z * 1.4));

        col += (neonCol * tube * (1.0 + fresnel * 0.85) + vec3(0.85, 0.95, 1.0) * spec * exp(-dArch * 22.0)) * archEnergy * fog * reflectAtten * 0.28;
    }

    float horizonHaze = exp(-abs(uv.y - floorY) * (7.5 - uFogDensity * 2.5));
    col += mix(vec3(0.06, 0.32, 0.78), vec3(0.55, 0.14, 0.75), 0.5 + 0.5 * sin(cyc)) * horizonHaze * (0.35 + midShape * 0.6);

    col = (1.0 - exp(-col * 1.3));
    float alpha = 1.0;
    gl_FragColor = vec4(col, alpha);
}
