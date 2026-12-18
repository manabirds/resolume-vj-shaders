/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "scale", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "facetSharpness", "TYPE": "float", "DEFAULT": 16.0, "MIN": 4.0, "MAX": 32.0 },
    { "NAME": "dispersion", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.01, "MAX": 0.15 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "gemTone", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec2 hash2(vec2 p) {
    return fract(sin(vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)))) * 43758.5453);
}

vec3 voronoi(vec2 x, float t) {
    vec2 n = floor(x);
    vec2 f = fract(x);
    vec2 mr;
    float md = 8.0;
    for(int j = -1; j <= 1; j++) {
        for(int i = -1; i <= 1; i++) {
            vec2 g = vec2(float(i), float(j));
            vec2 o = hash2(n + g);
            o = 0.5 + 0.4 * sin(t + 6.2831853 * o);
            vec2 r = g + o - f;
            float d = dot(r, r);
            if(d < md) { md = d; mr = r; }
        }
    }
    return vec3(sqrt(md), mr);
}

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * 0.78539816;
    vec2 lightDir = normalize(vec2(cos(t), sin(t)));

    float mask = smoothstep(0.65, 0.25, length(uv));
    vec2 p = uv * scale;

    vec3 vR = voronoi(p + lightDir * dispersion, t);
    vec3 vG = voronoi(p, t);
    vec3 vB = voronoi(p - lightDir * dispersion, t);

    vec2 norm = normalize(vG.yz + 0.001);
    float spec = pow(max(dot(norm, lightDir), 0.0), facetSharpness) * 2.0;
    float edge = pow(1.0 - abs(vG.x * 2.0 - 1.0), 3.0);

    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0);
    spec *= (1.0 + beat * 0.7 + audioHigh * 1.5);

    vec3 baseTint = hsv2rgb(vec3(gemTone, 0.75, 0.9));
    vec3 col = vec3(vR.x, vG.x, vB.x) * baseTint * edge;
    col += vec3(spec) + vec3(0.1, 0.6, 1.0) * spec * 0.5;
    col *= mask * glowIntensity;

    col = clamp(col, 0.0, 1.0);
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
