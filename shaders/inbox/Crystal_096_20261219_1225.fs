/*{
  "ISFVSN": "2.0",
  "TYPE": "IMAGE",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.08, "MIN": 0.01, "MAX": 0.3 },
    { "NAME": "uFacetScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uAudioMed", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec2 hash(vec2 p) {
    return fract(sin(vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)))) * 43758.5453);
}

float voronoi(vec2 p, float t) {
    vec2 g = floor(p);
    vec2 f = fract(p);
    float md = 8.0;
    for (int y = -1; y <= 1; y++) {
        for (int x = -1; x <= 1; x++) {
            vec2 o = hash(g + vec2(float(x), float(y)));
            vec2 r = vec2(float(x), float(y)) + 0.5 + 0.4 * sin(t + 6.2831 * o) - f;
            md = min(md, dot(r, r));
        }
    }
    return sqrt(md);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
    float audio = pow(clamp(uAudioMed + audioMed, 0.0, 1.0), 2.5);

    float mask = smoothstep(0.7, 0.15, length(uv));
    vec2 st = uv * uFacetScale;

    float dR = voronoi(st + vec2(uDispersion, 0.0), t);
    float dG = voronoi(st, t);
    float dB = voronoi(st - vec2(uDispersion, 0.0), t);

    vec3 lightDir = normalize(vec3(cos(t), sin(t), 0.7));
    float specR = pow(max(1.0 - dR, 0.0), 8.0);
    float specG = pow(max(1.0 - dG, 0.0), 8.0);
    float specB = pow(max(1.0 - dB, 0.0), 8.0);

    vec3 col = vec3(specR, specG, specB) * (2.0 + audio * 3.0);
    col += vec3(0.1, 0.3, 0.8) * (1.0 - dG) * mask;
    col *= mask;

    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}
