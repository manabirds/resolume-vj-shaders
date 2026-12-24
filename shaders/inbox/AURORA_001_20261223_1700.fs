/*{
  "ISFVSN": "2.0",
  "CREDIT": "Resolume Arena 7 Expert",
  "DESCRIPTION": "Full-frame anisotropic FBM aurora curtains for Layer 4 main visual loop.",
  "CATEGORIES": ["Aurora", "Background"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uHeight", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.1, "MAX": 0.7 },
    { "NAME": "uIntensity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.4, "MAX": 2.5 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
#define TWO_PI 6.28318530718

float noise(vec2 p) {
    return fract(sin(dot(p, vec2(12.9898, 78.233))) * 43758.5453123);
}

float fbm(vec2 p) {
    float f = 0.0;
    float w = 0.5;
    for (int i = 0; i < 4; i++) {
        f += w * noise(p);
        p *= 2.0;
        w *= 0.5;
    }
    return f;
}

float shapeAudio(float a) {
    return pow(clamp(a, 0.0, 1.0), 2.5);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * TWO_PI;
    vec2 tCircle = vec2(cos(t), sin(t));
    
    vec2 st = vec2(uv.x * uScale + tCircle.x * 0.5, uv.y * 0.2 + tCircle.y * 0.2);
    float n = fbm(st);
    
    float curtainY = uv.y - (n * 0.4 - uHeight);
    float intensity = smoothstep(-0.1, 0.1, curtainY) * exp(-abs(curtainY) * 4.0);
    
    float audioBoost = shapeAudio(uAudioMid);
    intensity *= uIntensity * (1.0 + audioBoost * 1.5);
    
    vec3 col = vec3(0.05, 0.9, 0.5) * intensity;
    col += vec3(0.1, 0.4, 0.9) * intensity * 0.8;
    col += vec3(0.7, 0.1, 0.8) * intensity * n * 0.5;
    
    gl_FragColor = vec4(col, 1.0);
}
