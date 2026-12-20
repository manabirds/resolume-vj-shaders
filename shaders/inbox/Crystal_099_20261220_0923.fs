/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Prismatic Crystal & Diamond Facets",
  "CREDIT": "Resolume VJ Specialist",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "scale", "TYPE": "float", "DEFAULT": 4.5, "MIN": 2.0, "MAX": 10.0 },
    { "NAME": "dispersion", "TYPE": "float", "DEFAULT": 0.05, "MIN": 0.01, "MAX": 0.15 },
    { "NAME": "specularPower", "TYPE": "float", "DEFAULT": 32.0, "MIN": 8.0, "MAX": 64.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
vec2 hash22(vec2 p) {
    p = vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)));
    return -1.0 + 2.0 * fract(sin(p) * 43758.5453123);
}

vec3 voronoi(vec2 x, float t) {
    vec2 n = floor(x);
    vec2 f = fract(x);
    vec2 mg, mr;
    float md = 8.0;
    for (int j = -1; j <= 1; j++) {
        for (int i = -1; i <= 1; i++) {
            vec2 g = vec2(float(i), float(j));
            vec2 o = hash22(n + g);
            vec2 r = g + 0.5 * sin(t + 6.2831853 * o) - f;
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
    vec2 tCirc = vec2(cos(t), sin(t));

    vec2 p = uv * scale;
    vec3 v = voronoi(p, t);
    vec2 n2D = normalize(v.yz + vec2(0.001));
    vec3 normal = normalize(vec3(n2D * (1.0 - v.x), 0.45));

    vec3 lightDir = normalize(vec3(tCirc.x * 0.7, tCirc.y * 0.7, 0.9));
    vec3 viewDir = vec3(0.0, 0.0, 1.0);
    vec3 halfVec = normalize(lightDir + viewDir);

    float spec = pow(max(dot(normal, halfVec), 0.0), specularPower);
    spec += pow(max(dot(normal, halfVec), 0.0), 4.0) * 0.3;
    spec *= (1.0 + 2.0 * pow(clamp(audioMed, 0.0, 1.0), 2.5));

    float edge = smoothstep(0.0, 0.12, v.x);
    float facetDark = smoothstep(0.8, 0.0, v.x);

    vec3 gemTone1 = vec3(0.1, 0.7, 1.0);
    vec3 gemTone2 = vec3(0.8, 0.15, 0.95);
    vec3 gemTone3 = vec3(0.0, 0.95, 0.6);

    float tintMix = sin(t + dot(uv, vec2(2.0, 1.5)) + hueShift * 6.28) * 0.5 + 0.5;
    vec3 baseGem = mix(mix(gemTone1, gemTone2, tintMix), gemTone3, cos(t * 1.5) * 0.5 + 0.5);

    vec3 col = vec3(0.0);
    for (int c = 0; c < 3; c++) {
        float shift = float(c - 1) * dispersion;
        vec3 vDisp = voronoi(p + normal.xy * shift, t);
        float ray = pow(max(1.0 - vDisp.x, 0.0), 3.0);
        if (c == 0) col.r += ray;
        if (c == 1) col.g += ray;
        if (c == 2) col.b += ray;
    }

    col = col * baseGem * 1.6 + spec * vec3(1.0, 0.95, 0.9) * edge;
    col *= facetDark;

    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}
