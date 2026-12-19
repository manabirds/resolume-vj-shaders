/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Undulating Anisotropic Northern Lights Curtains",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uHeight", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.1, "MAX": 0.7 },
    { "NAME": "uIntensity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.4, "MAX": 2.5 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float hash12(vec2 p) { return fract(sin(dot(p, vec2(12.9898, 78.233))) * 43758.5453); }

float noise(vec2 p) {
    vec2 i = floor(p), f = fract(p);
    vec2 u = f * f * (3.0 - 2.0 * f);
    return mix(mix(hash12(i), hash12(i + vec2(1.0, 0.0)), u.x),
               mix(hash12(i + vec2(0.0, 1.0)), hash12(i + vec2(1.0, 1.0)), u.x), u.y);
}

vec3 auroraPalette(float t) {
    vec3 a = vec3(0.1, 0.5, 0.3);
    vec3 b = vec3(0.5, 0.4, 0.5);
    vec3 c = vec3(1.0, 1.0, 1.0);
    vec3 d = vec3(0.15 + hueShift, 0.55 + hueShift, 0.85 + hueShift);
    return a + b * cos(6.2831853 * (c * t + d));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    vec2 tCircle = vec2(cos(t), sin(t));
    float mid = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);

    vec3 finalCol = vec3(0.0);
    for (int i = 0; i < 3; i++) {
        float fi = float(i);
        vec2 p = vec2(uv.x * uScale + fi * 0.7, uv.y * 0.25);
        float wave = sin(uv.x * 2.5 + tCircle.x * 1.5 + fi) * uHeight;
        float n = noise(p * 2.0 + tCircle * 1.2) * 0.4 + noise(p * 5.0 - tCircle) * 0.2;
        
        float curtainY = uv.y - (wave + n * 0.25 - 0.1);
        if (curtainY > 0.0) {
            float glow = exp(-curtainY * (4.0 + fi * 2.0)) * smoothstep(0.0, 0.04, curtainY);
            vec3 col = auroraPalette(curtainY * 1.5 + fi * 0.3);
            finalCol += col * glow * (uIntensity + mid * 0.8);
        }
    }

    gl_FragColor = vec4(clamp(finalCol, 0.0, 1.0), 1.0);
}
