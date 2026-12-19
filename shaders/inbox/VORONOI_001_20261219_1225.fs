/*{
  "ISFVSN": "2.0",
  "TYPE": "IMAGE",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 14.0 },
    { "NAME": "uEdgeGlow", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.3, "MAX": 3.5 },
    { "NAME": "uFacetDepth", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec2 hash2(vec2 p) {
    p = vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)));
    return fract(sin(p) * 43758.5453123);
}

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
    vec2 st = uv * uScale;
    vec2 i_st = floor(st);
    vec2 f_st = fract(st);

    float f1 = 10.0;
    float f2 = 10.0;
    vec2 minVec = vec2(0.0);
    vec2 minId = vec2(0.0);

    for (int y = -1; y <= 1; y++) {
        for (int x = -1; x <= 1; x++) {
            vec2 neighbor = vec2(float(x), float(y));
            vec2 id = i_st + neighbor;
            vec2 rnd = hash2(id);
            vec2 offset = 0.5 + 0.45 * vec2(cos(t + rnd.x * 6.28318), sin(t + rnd.y * 6.28318));
            vec2 diff = neighbor + offset - f_st;
            float d = length(diff);
            if (d < f1) {
                f2 = f1;
                f1 = d;
                minVec = diff;
                minId = id;
            } else if (d < f2) {
                f2 = d;
            }
        }
    }

    float edgeDist = max(f2 - f1, 0.0001);
    float edge = (0.015 * uEdgeGlow) / (edgeDist + 0.008);
    vec2 cellHash = hash2(minId);
    float cellHue = fract(0.6 + cellHash.x * 0.25 + hueShift);
    vec3 cellBase = hsv2rgb(vec3(cellHue, 0.85, 0.65));

    vec2 normal2D = normalize(minVec + 1e-4);
    vec3 lightDir = normalize(vec3(cos(t), sin(t), 1.2));
    float facet = clamp(dot(vec3(normal2D, uFacetDepth * (1.0 - f1)), lightDir), 0.1, 1.0);
    float kick = pow(clamp(uAudioMid + audioMed, 0.0, 1.0), 2.5) * 1.5;

    vec3 col = cellBase * facet * (0.8 + kick * 0.4);
    vec3 edgeCol = mix(vec3(0.0, 0.9, 1.0), vec3(1.0, 0.1, 0.8), cellHash.y);
    col += edgeCol * edge;
    col = clamp(col / (1.0 + col * 0.4), 0.0, 1.0);

    gl_FragColor = vec4(col, 1.0);
}
