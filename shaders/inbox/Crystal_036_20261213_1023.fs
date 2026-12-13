/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gemScale", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "dispersion", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "specularPower", "TYPE": "float", "DEFAULT": 28.0, "MIN": 8.0, "MAX": 64.0 },
    { "NAME": "causticGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.15, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "gemColor", "TYPE": "color", "DEFAULT": [0.2, 0.65, 1.0, 1.0] }
  ]
}*/
vec2 hash2(vec2 p) {
    return fract(sin(vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)))) * 43758.5453);
}

vec3 voronoi(vec2 x, float t) {
    vec2 n = floor(x);
    vec2 f = fract(x);
    vec2 mg, mr;
    float md = 8.0;
    for(int j = -1; j <= 1; j++) {
        for(int i = -1; i <= 1; i++) {
            vec2 g = vec2(float(i), float(j));
            vec2 o = hash2(n + g);
            o = 0.5 + 0.45 * sin(t + 6.2831853 * o);
            vec2 r = g + o - f;
            float d = dot(r, r);
            if(d < md) {
                md = d;
                mr = r;
                mg = g;
            }
        }
    }
    float md2 = 8.0;
    for(int j = -1; j <= 1; j++) {
        for(int i = -1; i <= 1; i++) {
            vec2 g = mg + vec2(float(i), float(j));
            vec2 o = hash2(n + g);
            o = 0.5 + 0.45 * sin(t + 6.2831853 * o);
            vec2 r = g + o - f;
            if(dot(mr - r, mr - r) > 0.0001) {
                md2 = min(md2, dot(0.5 * (mr + r), normalize(r - mr)));
            }
        }
    }
    return vec3(sqrt(md), md2, hash2(n + mg).x);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProgress = mod(TIME * speed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853 + phase * 6.2831853 * 0.25;
    float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * audioBass * 0.4;

    float r = length(uv);
    float gemMask = smoothstep(0.75 + beatPulse * 0.2, 0.2, r);
    vec2 p = uv * (gemScale + beatPulse * 0.5);

    vec3 v = voronoi(p, t);
    vec3 vR = voronoi(p * (1.0 + dispersion * 0.06), t);
    vec3 vB = voronoi(p * (1.0 - dispersion * 0.06), t);

    vec2 eps = vec2(0.015, 0.0);
    float hC = v.x;
    float hX = voronoi(p + eps.xy, t).x;
    float hY = voronoi(p + eps.yx, t).x;
    vec3 normal = normalize(vec3((hX - hC) / eps.x, (hY - hC) / eps.x, 0.45));

    vec3 lightDir = normalize(vec3(cos(t), sin(t), 0.85));
    float diff = max(dot(normal, lightDir), 0.0);
    vec3 viewDir = vec3(0.0, 0.0, 1.0);
    vec3 halfV = normalize(lightDir + viewDir);
    float spec = pow(max(dot(normal, halfV), 0.0), specularPower);

    float edges = 1.0 - smoothstep(0.02, 0.1, v.y);
    float caustic = pow(v.x, 1.8) * 1.5 + edges * 2.0;

    vec3 basePalette = 0.5 + 0.5 * cos(hueShift * 6.2831853 + v.z * 4.0 + vec3(0.0, 2.0, 4.0));
    basePalette = mix(basePalette, gemColor.rgb, 0.6);

    vec3 col = vec3(0.0);
    col.r = (vR.x * 0.8 + spec * 1.2) * (basePalette.r + 0.2);
    col.g = (v.x * 0.8 + spec * 1.0) * basePalette.g;
    col.b = (vB.x * 0.8 + spec * 1.4) * (basePalette.b + 0.3);
    col += caustic * causticGlow * basePalette * (0.5 + 0.5 * audioHigh);
    col += spec * 1.5;
    col *= gemMask;

    col = clamp(col / (1.0 + col * 0.3), 0.0, 1.0);
    gl_FragColor = vec4(col, 1.0);
}
