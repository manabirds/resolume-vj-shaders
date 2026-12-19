/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer4] Dazzling Prismatic Crystal & Diamond Facet Main Visual",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "scale", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "dispersion", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.0, "MAX": 0.15 },
    { "NAME": "specularExp", "TYPE": "float", "DEFAULT": 32.0, "MIN": 8.0, "MAX": 64.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec2 hash22(vec2 p) {
    vec3 p3 = fract(vec3(p.xyx) * vec3(0.1031, 0.1030, 0.0973));
    p3 += dot(p3, p3.yzx + 33.33);
    return fract((p3.xx + p3.yz) * p3.zy);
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
    return vec3(sqrt(md), normalize(mr + vec2(0.001)));
}

vec3 rotateHue(vec3 col, float shift) {
    vec3 k = vec3(0.57735);
    float c = cos(shift * 6.2831853);
    float s = sin(shift * 6.2831853);
    return col * c + cross(k, col) * s + k * dot(k, col) * (1.0 - c);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopT = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.3;

    vec2 p = uv * scale;
    vec3 v = voronoi(p, loopT);
    float facetDist = v.x;
    vec2 facetNormal2D = v.yz;
    vec3 N = normalize(vec3(facetNormal2D, 0.35));

    vec3 lightPos = vec3(cos(loopT) * 1.5, sin(loopT) * 1.5, 1.2);
    vec3 L = normalize(lightPos - vec3(uv, 0.0));
    vec3 V = vec3(0.0, 0.0, 1.0);
    vec3 H = normalize(L + V);

    float diff = max(dot(N, L), 0.0);
    float spec = pow(max(dot(N, H), 0.0), specularExp) * (1.0 + audioHigh * 1.5);

    vec3 gemTone = mix(vec3(0.05, 0.3, 0.9), vec3(0.6, 0.05, 0.8), sin(uv.x * 2.0 + loopT) * 0.5 + 0.5);
    gemTone = mix(gemTone, vec3(0.05, 0.8, 0.5), cos(uv.y * 2.0 + loopT) * 0.5 + 0.5);

    vec3 refrCol;
    refrCol.r = sin(facetDist * 22.0 - dispersion * 40.0 + loopT) * 0.5 + 0.5;
    refrCol.g = sin(facetDist * 22.0 + loopT) * 0.5 + 0.5;
    refrCol.b = sin(facetDist * 22.0 + dispersion * 40.0 + loopT) * 0.5 + 0.5;

    float edge = 1.0 - smoothstep(0.0, 0.12, facetDist);
    vec3 col = gemTone * (diff * 0.8 + 0.2) + refrCol * 0.45 + vec3(spec) * 1.2;
    col += vec3(0.8, 0.9, 1.0) * edge * (0.8 + beat);
    col *= glowIntensity;

    col = rotateHue(col, hueShift);
    gl_FragColor = vec4(col, 1.0);
}
