/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Luminous Stained-Glass Voronoi with Faceted Shading",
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
    return fract(sin(vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)))) * 43758.5453);
}

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    vec2 tRot = vec2(cos(t), sin(t));
    
    vec2 st = uv * uScale;
    vec2 i_st = floor(st);
    vec2 f_st = fract(st);

    float f1 = 8.0, f2 = 8.0;
    vec2 mr, cellId;

    for (int y = -1; y <= 1; y++) {
        for (int x = -1; x <= 1; x++) {
            vec2 neighbor = vec2(float(x), float(y));
            vec2 rnd = hash2(i_st + neighbor);
            vec2 pos = 0.5 + 0.35 * vec2(sin(rnd.x * 6.28318 + tRot.x * 2.0), cos(rnd.y * 6.28318 + tRot.y * 2.0));
            vec2 diff = neighbor + pos - f_st;
            float d = dot(diff, diff);
            if (d < f1) {
                f2 = f1;
                f1 = d;
                mr = diff;
                cellId = i_st + neighbor;
            } else if (d < f2) {
                f2 = d;
            }
        }
    }
    f1 = sqrt(f1);
    f2 = sqrt(f2);
    float borderDist = max(f2 - f1, 0.001);
    float edgeGlow = (0.04 / (borderDist + 0.03)) * uEdgeGlow;
    
    vec2 h = hash2(cellId);
    float hue = fract(0.58 + h.x * 0.3 + hueShift);
    vec3 cellColor = hsv2rgb(vec3(hue, 0.75, 0.35 + 0.25 * h.y));
    
    vec3 normal = normalize(vec3(-mr * uFacetDepth, 0.55));
    vec3 lightDir = normalize(vec3(cos(t * 0.5), sin(t * 0.5), 0.8));
    float diff = max(dot(normal, lightDir), 0.0);
    float spec = pow(max(dot(reflect(-lightDir, normal), vec3(0.0, 0.0, 1.0)), 0.0), 12.0);
    
    float midReact = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    vec3 edgeColor = mix(vec3(0.0, 0.9, 1.0), vec3(1.0, 0.1, 0.7), sin(borderDist * 8.0 + t) * 0.5 + 0.5);
    
    vec3 col = cellColor * (0.4 + 0.6 * diff) + vec3(spec * 0.6) + edgeColor * edgeGlow;
    col += edgeColor * midReact * 0.6;
    
    gl_FragColor = vec4(col, 1.0);
}
