/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "Anisotropic FBM aurora curtains for main visual loop.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uHeight", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.1, "MAX": 0.7 },
    { "NAME": "uIntensity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.4, "MAX": 2.5 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

float noise(vec2 p) {
    return sin(p.x * 12.9898 + p.y * 78.233) * 43758.5453123;
}

float fbm(vec2 p) {
    float f = 0.0;
    float w = 0.5;
    for(int i = 0; i < 4; i++) {
        f += w * sin(p.x + cos(p.y));
        p *= 2.0;
        w *= 0.5;
    }
    return f;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    vec2 tCircle = vec2(cos(t), sin(t));
    
    vec2 p = uv * uScale;
    p.x += tCircle.x * 0.5;
    p.y -= uHeight;
    
    float n = fbm(vec2(p.x, p.y * 0.2 + tCircle.y * 0.3));
    float curtain = smoothstep(-0.2, 0.8, n - abs(p.y));
    
    float audioBoost = shapeAudio(uAudioMid);
    curtain *= (1.0 + audioBoost * 1.5);
    
    vec3 col = mix(vec3(0.0, 0.4, 0.2), vec3(0.0, 0.9, 0.7), curtain);
    col = mix(col, vec3(0.4, 0.1, 0.8), curtain * 0.5 * abs(uv.x));
    col *= uIntensity;
    
    gl_FragColor = vec4(col, 1.0);
}
