/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Luminous Voronoi Stained Glass Facets Layer 4 Main Visual Loop",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 14.0 },
    { "NAME": "uEdgeGlow", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.3, "MAX": 3.5 },
    { "NAME": "uFacetDepth", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uHueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec2 hash22(vec2 p) {
    vec3 a = fract(vec3(p.xyx) * vec3(123.34, 234.34, 345.65));
    a += dot(a, a + 34.45);
    return fract(vec2(a.x * a.y, a.y * a.z));
}

vec3 hueRotate(vec3 col, float a) {
    vec3 k = vec3(0.57735);
    float c = cos(a * 6.2831853);
    return col * c + cross(k, col) * sin(a * 6.2831853) + k * dot(k, col) * (1.0 - c);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float midKick = pow(clamp(max(uAudioMid, audioMed), 0.0, 1.0), 2.5);

    vec2 st = uv * uScale;
    vec2 i_st = floor(st);
    vec2 f_st = fract(st);

    vec2 mr = vec2(0.0);
    vec2 mg = vec2(0.0);
    float f1 = 8.0;
    float f2 = 8.0;

    for(int y = -1; y <= 1; y++) {
        for(int x = -1; x <= 1; x++) {
            vec2 g = vec2(float(x), float(y));
            vec2 o = hash22(i_st + g);
            vec2 jitter = vec2(cos(t + o.x * 6.28318), sin(t + o.y * 6.28318)) * 0.35;
            vec2 r = g + 0.5 + jitter - f_st;
            float d = dot(r, r);
            if(d < f1) {
                f2 = f1;
                f1 = d;
                mr = r;
                mg = g;
            } else if(d < f2) {
                f2 = d;
            }
        }
    }

    f1 = sqrt(f1);
    f2 = sqrt(f2);
    float edgeDist = f2 - f1;

    vec2 cellID = i_st + mg;
    vec2 cellHash = hash22(cellID);
    vec3 palette[3];
    palette[0] = vec3(0.05, 0.2, 0.85); // Sapphire
    palette[1] = vec3(0.28, 0.05, 0.6); // Indigo
    palette[2] = vec3(0.7, 0.1, 0.85);  // Amethyst
    vec3 interiorCol = mix(palette[0], palette[1], cellHash.x);
    interiorCol = mix(interiorCol, palette[2], cellHash.y);

    float facet = clamp(dot(normalize(mr + vec2(0.001)), vec2(0.707, 0.707)), 0.0, 1.0);
    interiorCol += vec3(0.3, 0.6, 1.0) * (facet * uFacetDepth * 0.7);
    interiorCol *= (0.4 + 0.6 * f1) * (1.0 + midKick * 0.8);

    float edge = 0.025 / (edgeDist + 0.012);
    vec3 edgeColor = mix(vec3(0.0, 1.0, 0.9), vec3(1.0, 0.0, 0.6), sin(cellHash.x * 6.28 + t) * 0.5 + 0.5);
    vec3 col = interiorCol + edgeColor * (edge * uEdgeGlow);

    col = hueRotate(col, uHueShift);
    gl_FragColor = vec4(col, 1.0);
}
