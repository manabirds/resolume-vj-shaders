/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Dazzling Prismatic Crystal & Diamond Facet Refraction",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "facetScale", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "dispersion", "TYPE": "float", "DEFAULT": 0.08, "MIN": 0.0, "MAX": 0.25 },
    { "NAME": "causticBoost", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "roughness", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.1, "MAX": 1.0 },
    { "NAME": "gemTone", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec2 hash2(vec2 p) {
    return fract(sin(vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)))) * 43758.5453);
}

vec3 voronoiFacets(vec2 x, float t) {
    vec2 n = floor(x);
    vec2 f = fract(x);
    vec2 mg, mr;
    float md = 8.0;
    for (int j = -1; j <= 1; j++) {
        for (int i = -1; i <= 1; i++) {
            vec2 g = vec2(float(i), float(j));
            vec2 o = hash2(n + g);
            o = 0.5 + 0.45 * sin(t + 6.2831853 * o);
            vec2 r = g + o - f;
            float d = dot(r, r);
            if (d < md) {
                md = d;
                mr = r;
                mg = g;
            }
        }
    }
    return vec3(sqrt(md), mr);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    vec2 loopCirc = vec2(cos(t), sin(t));
    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

    vec2 p = uv * facetScale;
    vec3 v = voronoiFacets(p, t);
    vec2 facetNormal2D = normalize(v.yz + 0.001);
    vec3 norm = normalize(vec3(facetNormal2D * 0.7, 1.0 - v.x * 0.8));

    vec3 lightPos = vec3(loopCirc.x * 2.0, loopCirc.y * 2.0, 2.5);
    vec3 lightDir = normalize(lightPos - vec3(uv, 0.0));
    vec3 viewDir = vec3(0.0, 0.0, 1.0);
    vec3 halfVec = normalize(lightDir + viewDir);

    // Facet Specular & Caustic glitter
    float spec = pow(max(dot(norm, halfVec), 0.0), 40.0 / roughness);
    float edge = smoothstep(0.05, 0.0, v.x);

    // Prismatic RGB Refraction Split
    vec3 refrR = refract(-viewDir, norm, 0.75 - dispersion);
    vec3 refrG = refract(-viewDir, norm, 0.75);
    vec3 refrB = refract(-viewDir, norm, 0.75 + dispersion);

    float rGlow = pow(abs(dot(refrR, lightDir)), 8.0);
    float gGlow = pow(abs(dot(refrG, lightDir)), 8.0);
    float bGlow = pow(abs(dot(refrB, lightDir)), 8.0);
    vec3 prism = vec3(rGlow, gGlow, bGlow) * 1.6;

    // Gemstone Palettes: 0: Sapphire/Cyan, 1: Amethyst/Magenta, 2: Emerald/Gold, 3: Opal
    vec3 baseColor = vec3(0.1, 0.6, 1.0);
    if (gemTone > 0.5 && gemTone < 1.5) baseColor = vec3(0.85, 0.15, 0.95);
    else if (gemTone >= 1.5 && gemTone < 2.5) baseColor = vec3(0.1, 0.95, 0.5);
    else if (gemTone >= 2.5) baseColor = vec3(0.95, 0.7, 0.9);

    vec3 col = baseColor * (0.15 + v.x * 0.3) + prism * causticBoost;
    col += vec3(1.0) * spec * (1.2 + beat * 0.8);
    col += vec3(0.8, 0.9, 1.0) * edge * 0.8;

    if (hueShift > 0.001) {
        col = fract(col + hueShift);
    }
    col = col / (1.0 + col * 0.35);

    gl_FragColor = vec4(col, 1.0);
}
