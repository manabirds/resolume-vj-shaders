/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Dazzling Prismatic Crystal & Diamond Facet Overlay",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "dispersion", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.0, "MAX": 0.15 },
    { "NAME": "facetScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 2.0, "MAX": 8.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "specularBoost", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.3, "MAX": 2.5 }
  ]
}*/
#define TWO_PI 6.28318530718

vec2 hash2(vec2 p) {
    return fract(sin(vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)))) * 43758.5453);
}

// Returns distance and normal of voronoi facet
vec3 voronoi(in vec2 x, in float t) {
    vec2 n = floor(x);
    vec2 f = fract(x);
    vec2 mg, mr;
    float md = 8.0;
    for (int j = -1; j <= 1; j++) {
        for (int i = -1; i <= 1; i++) {
            vec2 g = vec2(float(i), float(j));
            vec2 o = hash2(n + g);
            o = 0.5 + 0.4 * sin(t + TWO_PI * o);
            vec2 r = g + o - f;
            float d = dot(r, r);
            if (d < md) {
                md = d;
                mr = r;
                mg = g;
            }
        }
    }
    return vec3(sqrt(md), normalize(mr + vec2(1e-4)));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * TWO_PI / 8.0;
    float kick = pow(clamp(audioHigh, 0.0, 1.0), 2.5);

    // Subtle center oval mask to concentrate crystal around mid
    float mask = smoothstep(0.95, 0.2, length(uv * vec2(1.0, 1.3)));

    vec3 col = vec3(0.0);
    vec3 lightDir = normalize(vec3(cos(t), sin(t), 0.7));

    // RGB chromatic dispersion sampling
    for (int c = 0; c < 3; c++) {
        float shift = (float(c) - 1.0) * dispersion;
        vec2 p = (uv + normalize(uv + 1e-4) * shift) * facetScale;
        vec3 v = voronoi(p, t);
        vec3 norm = vec3(v.y, v.z, 0.6);
        norm = normalize(norm);

        float diff = max(0.0, dot(norm, lightDir));
        vec3 ref = reflect(-lightDir, norm);
        float spec = pow(max(0.0, ref.z), 16.0) * specularBoost;
        float facetEdge = smoothstep(0.02, 0.08, v.x);

        float val = diff * 0.4 + spec * 1.5 + (1.0 - facetEdge) * 0.6;
        if (c == 0) col.r += val;
        if (c == 1) col.g += val;
        if (c == 2) col.b += val;
    }

    col *= mask * (1.0 + kick * 1.5);
    
    // Palette tint: sapphire, emerald, amethyst
    vec3 tint = vec3(0.6 + 0.4 * cos(t + hueShift * TWO_PI),
                     0.7 + 0.3 * sin(t * 1.3),
                     0.9 + 0.1 * cos(t * 0.7));
    col *= tint;

    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
