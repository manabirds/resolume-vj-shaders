/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Art Deco architectural double-line stepped arches, chevron pillars, and sunburst fans with 2.5D analytical SDF normals, orbiting 3D light, and center logo safe zone",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.05, "MIN": 0.5, "MAX": 2.2 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.44, "MIN": 0.35, "MAX": 0.72 },
    { "NAME": "uStepCount", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0 },
    { "NAME": "uRayCount", "TYPE": "float", "DEFAULT": 9.0, "MIN": 3.0, "MAX": 18.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
const float PI = 3.14159265359;
const float TAU = 6.28318530718;

float decoSdf(vec2 m, float gap, float steps, float rays) {
    float pillarX = abs(m.x - gap - 0.06);
    float stepBand = clamp(floor((m.x - gap) * steps * 3.0) / (steps * 3.0), 0.0, 0.45);
    float archDist = abs(max(m.x - stepBand * 0.45, abs(m.y) * 0.82 + stepBand * 0.35) - (gap + 0.05));
    float doubleArch = min(archDist, abs(archDist - 0.022));

    float chevron = abs(fract((abs(m.y) + m.x * 0.85) * 6.5) - 0.5) * 0.14;
    float pillarMask = smoothstep(0.08, 0.01, pillarX);
    float chevronLine = mix(1.0, chevron, pillarMask);

    vec2 corner = vec2(max(m.x - gap * 0.9, 0.0), max(abs(m.y) - 0.18, 0.0));
    float cornerAng = atan(corner.y, max(corner.x, 1e-4));
    float raySpacing = (PI * 0.5) / max(rays, 3.0);
    float rayDist = abs(mod(cornerAng, raySpacing) - 0.5 * raySpacing) * length(corner);
    float fanMask = smoothstep(0.08, 0.25, length(corner)) * (1.0 - smoothstep(0.55, 0.78, length(corner)));
    float fanLine = mix(1.0, rayDist, fanMask);

    return min(min(doubleArch, pillarX), min(chevronLine, fanLine));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

    float lowBand = pow(clamp(max(uAudioLow, audioBass), 0.0, 1.0), 2.5);
    float midBand = pow(clamp(max(uAudioMid, audioMed), 0.0, 1.0), 2.5);
    float highBand = pow(clamp(max(uAudioHigh, audioHigh), 0.0, 1.0), 2.5);

    float loopAngle = (TIME / 8.0) * TAU;
    vec2 p = uv * uScale;
    vec2 m = vec2(abs(p.x), p.y);
    float safeMask = smoothstep(uCenterGap - 0.015, uCenterGap + 0.035, max(abs(uv.x), abs(uv.y) * 0.85));

    float steps = floor(uStepCount + 0.5);
    float rays = floor(uRayCount + 0.5);
    float d0 = decoSdf(m, uCenterGap, steps, rays);

    // 2.5D analytical SDF surface normals & orbiting 3D point light
    float eps = 0.0025;
    float dx = decoSdf(m + vec2(eps, 0.0), uCenterGap, steps, rays) - d0;
    float dy = decoSdf(m + vec2(0.0, eps), uCenterGap, steps, rays) - d0;
    vec3 nrm = normalize(vec3(-dx / eps, -dy / eps, 0.42));

    float lAng = loopAngle + TIME * uSpeed * 0.6 + midBand * 1.1;
    vec3 lightPos = vec3(cos(lAng) * 0.85, sin(lAng) * 0.65, 0.75);
    vec3 lightDir = normalize(lightPos - vec3(p, 0.0));
    vec3 viewDir = normalize(vec3(0.0, 0.0, 1.0));
    vec3 halfVec = normalize(lightDir + viewDir);

    float spec = pow(max(dot(nrm, halfVec), 0.0), 32.0);
    float fresnel = pow(clamp(1.0 - max(dot(nrm, viewDir), 0.0), 0.0, 1.0), 2.5);

    float aa = max(fwidth(d0), 0.0012);
    float razorLine = 1.0 - smoothstep(0.0028, 0.0028 + aa * 1.6, d0);
    float bevelGlow = exp(-d0 * 52.0);

    float pillarSweep = pow(0.5 + 0.5 * sin(abs(p.y) * 10.0 - TIME * uSpeed * 4.2 + loopAngle), 5.0);
    float beatBoost = 0.55 + 1.45 * lowBand * pillarSweep;

    vec3 colPlatinum = vec3(0.90, 0.94, 0.98);
    vec3 colCyan = vec3(0.14, 0.86, 1.0);
    vec3 colChampagne = vec3(0.98, 0.88, 0.66);

    vec3 metallicHue = mix(colPlatinum, colCyan, clamp(fresnel * 0.85 + 0.25 * sin(m.x * 8.0), 0.0, 1.0));
    metallicHue = mix(metallicHue, colChampagne, clamp(spec * 0.7 + 0.25 * highBand, 0.0, 1.0));

    vec3 col = metallicHue * (razorLine * (0.95 + beatBoost) + bevelGlow * 0.42 * uGlow);
    col += colPlatinum * spec * bevelGlow * 0.85;
    col *= safeMask;

    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
