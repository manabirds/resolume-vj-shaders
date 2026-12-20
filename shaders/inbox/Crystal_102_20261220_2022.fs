/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "LABEL": "Prismatic Crystal Facets",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Dazzling Prismatic Crystal Overlay",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 10.0 },
    { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.0, "MAX": 0.1 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec2 hash22(vec2 p) {
    p = vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)));
    return fract(sin(p) * 43758.5453123);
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
            o = 0.5 + 0.5 * sin(t + 6.2831 * o);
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

vec3 hueShift(vec3 color, float hue) {
    const vec3 k = vec3(0.57735, 0.57735, 0.57735);
    float cosAngle = cos(hue * 6.2831853);
    return color * cosAngle + cross(k, color) * sin(hue * 6.2831853) + k * dot(k, color) * (1.0 - cosAngle);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float audioPulse = pow(clamp(uAudioMid, 0.0, 1.0), 2.5) * 0.5;
    
    vec2 st = uv * uScale;
    vec3 v = voronoi(st, t);
    vec2 facetNormal = normalize(v.yz + 0.0001);
    
    vec3 lightDir = normalize(vec3(cos(t), sin(t), 1.0 + audioPulse));
    float spec = 0.0;
    vec3 col = vec3(0.0);
    
    // Spectral Dispersion
    for (int i = 0; i < 3; i++) {
        float shift = float(i - 1) * uDispersion;
        vec3 vShift = voronoi(st + facetNormal * shift, t);
        vec3 N = normalize(vec3(vShift.yz, 0.4));
        float diff = max(dot(N, lightDir), 0.0);
        vec3 H = normalize(lightDir + vec3(0.0, 0.0, 1.0));
        spec += pow(max(dot(N, H), 0.0), 32.0);
        col[i] = diff * 0.8 + vShift.x * 0.5;
    }
    
    col += vec3(spec);
    col *= smoothstep(0.8, 0.1, length(uv)); // Vignette
    
    vec3 gemTone = mix(vec3(0.1, 0.4, 0.9), vec3(0.9, 0.2, 0.8), sin(v.x * 10.0 + t) * 0.5 + 0.5);
    col = mix(col, gemTone, 0.4);
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    col = hueShift(col, hueShift);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
