/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Prismatic Crystal Facets [Layer4]",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "density", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 14.0 },
    { "NAME": "dispersion", "TYPE": "float", "DEFAULT": 0.05, "MIN": 0.01, "MAX": 0.15 },
    { "NAME": "specularGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "audioBoost", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.5 }
  ]
}*/
vec2 hash2(vec2 p) {
    return fract(sin(vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)))) * 43758.5453);
}

vec3 voronoi(vec2 x, float t) {
    vec2 n = floor(x), f = fract(x);
    vec2 mr;
    float md = 8.0;
    for (int j = -1; j <= 1; j++) {
        for (int i = -1; i <= 1; i++) {
            vec2 g = vec2(float(i), float(j));
            vec2 o = hash2(n + g);
            o = 0.5 + 0.45 * sin(t + 6.2831853 * o);
            vec2 r = g + o - f;
            float d = dot(r, r);
            if (d < md) { md = d; mr = r; }
        }
    }
    return vec3(sqrt(md), mr);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
    float bass = pow(clamp(audioBass, 0.0, 1.0), 2.5) * audioBoost;

    vec2 uvScaled = uv * density;
    vec3 v = voronoi(uvScaled, t);
    vec3 norm = normalize(vec3(-v.yz, 0.65));
    vec3 lightDir = normalize(vec3(cos(t), sin(t), 1.2));
    vec3 viewDir = vec3(0.0, 0.0, 1.0);

    vec3 col = vec3(0.0);
    for (int k = 0; k < 3; k++) {
        float disp = float(k - 1) * dispersion;
        vec3 nDisp = normalize(norm + vec3(disp, -disp, 0.0));
        vec3 halfDir = normalize(lightDir + viewDir);
        float spec = pow(max(dot(nDisp, halfDir), 0.0), 32.0 + bass * 40.0);
        float facet = max(dot(nDisp, lightDir), 0.05);
        col[k] = facet * 0.4 + spec * specularGlow * (1.0 + bass * 2.0);
    }

    vec3 gem = 0.5 + 0.5 * cos(vec3(0.0, 1.5, 3.0) + v.x * 4.0 + hueShift * 6.2831853 + t * 0.5);
    col = mix(col * gem, gem, 0.3) + vec3(0.9, 0.95, 1.0) * pow(col.g, 3.0);
    col *= smoothstep(1.3, 0.4, length(uv));
    gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
