/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "DESCRIPTION": "Prismatic Crystal Facet Core",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "facetScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 10.0 },
    { "NAME": "dispersion", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "causticGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "gemColor", "TYPE": "color", "DEFAULT": [0.15, 0.75, 1.0, 1.0] },
    { "NAME": "pulse", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.5 }
  ]
}*/
vec2 hash2(vec2 p) {
    p = vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)));
    return fract(sin(p) * 43758.5453123);
}

vec3 voronoi(vec2 x, float t) {
    vec2 n = floor(x);
    vec2 f = fract(x);
    vec2 mr;
    float md = 8.0;
    for (int j = -1; j <= 1; j++) {
        for (int i = -1; i <= 1; i++) {
            vec2 g = vec2(float(i), float(j));
            vec2 o = hash2(n + g);
            o = 0.5 + 0.45 * sin(t + 6.2831853 * o);
            vec2 r = g + o - f;
            float d = dot(r, r);
            if (d < md) {
                md = d;
                mr = r;
            }
        }
    }
    return vec3(sqrt(md), mr);
}

vec3 palette(float t, vec3 a, vec3 b, vec3 c, vec3 d) {
    return a + b * cos(6.2831853 * (c * t + d));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
    float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass) * pulse;

    float rad = length(uv);
    float mask = smoothstep(0.7 + beatPulse * 0.1, 0.15, rad);
    if (mask <= 0.001) {
        gl_FragColor = vec4(0.0);
        return;
    }

    float rotAng = sin(t * 0.5) * 0.5;
    mat2 rot = mat2(cos(rotAng), -sin(rotAng), sin(rotAng), cos(rotAng));
    vec2 p = rot * uv * (facetScale + beatPulse * 0.5);

    vec3 vR = voronoi(p + uv * dispersion * 0.25, t);
    vec3 vG = voronoi(p, t);
    vec3 vB = voronoi(p - uv * dispersion * 0.25, t);

    vec3 norm = normalize(vec3(vG.y, vG.z, 0.45));
    vec3 lightDir = normalize(vec3(cos(t), sin(t), 0.75));
    float diff = max(dot(norm, lightDir), 0.0);
    float spec = pow(max(dot(reflect(-lightDir, norm), vec3(0.0, 0.0, 1.0)), 0.0), 32.0);

    float edge = smoothstep(0.02, 0.08, abs(vG.x - 0.5));
    float edgeGlow = (1.0 - edge) * causticGlow * 1.5;

    vec3 baseCol = palette(vG.x + hueShift + t * 0.1, vec3(0.5), vec3(0.5), vec3(1.0), vec3(0.0, 0.33, 0.67));
    baseCol = mix(baseCol, gemColor.rgb, 0.5);

    vec3 col = vec3(0.0);
    col.r = (vR.x * 0.6 + spec * 1.2) * baseCol.r;
    col.g = (vG.x * 0.6 + spec * 1.2) * baseCol.g;
    col.b = (vB.x * 0.6 + spec * 1.2) * baseCol.b;
    col += edgeGlow * gemColor.rgb + spec * 0.8;
    col *= mask;

    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
