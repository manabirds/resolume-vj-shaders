/*{
  "ISFVSN": "2.0",
  "TYPE": "IMAGE",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uHeight", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.1, "MAX": 0.7 },
    { "NAME": "uIntensity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.4, "MAX": 2.5 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float hash21(vec2 p) {
    return fract(sin(dot(p, vec2(12.9898, 78.233))) * 43758.5453123);
}

float fbm(vec2 p) {
    float f = 0.0;
    f += 0.5000 * hash21(floor(p)); p *= 2.02;
    f += 0.2500 * hash21(floor(p)); p *= 2.03;
    f += 0.1250 * hash21(floor(p));
    return f;
}

vec3 palette(float h) {
    vec3 a = vec3(0.1, 0.5, 0.4);
    vec3 b = vec3(0.5, 0.5, 0.5);
    vec3 c = vec3(1.0, 1.0, 1.0);
    vec3 d = vec3(0.2, 0.5, 0.8) + hueShift;
    return a + b * cos(6.28318 * (c * h + d));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
    float audio = pow(clamp(uAudioMid + audioMed, 0.0, 1.0), 2.5);

    vec3 col = vec3(0.0);

    for (int i = 0; i < 4; i++) {
        float fi = float(i);
        vec2 p = vec2(uv.x * uScale + fi * 1.5, uv.y * 0.35);
        float wave = sin(p.x * 2.0 + t + fi) * 0.12 + cos(p.x * 3.5 - t * 0.8) * 0.08;
        float curtainBase = (uv.y + uHeight + wave);
        
        float curtainNoise = fbm(vec2(p.x * 1.5, p.y * 8.0 + t * 2.0));
        float lumEdge = smoothstep(0.0, 0.08, curtainBase);
        float falloff = exp(-curtainBase * 3.0) * lumEdge;
        
        float intensity = falloff * (0.6 + 0.4 * curtainNoise);
        vec3 curtainCol = palette(fi * 0.2 + uv.y * 0.5 + t * 0.1);
        col += curtainCol * intensity * uIntensity;
    }

    col *= (1.0 + audio * 1.5);
    col = clamp(col / (1.0 + col * 0.3), 0.0, 1.0);
    gl_FragColor = vec4(col, 1.0);
}
