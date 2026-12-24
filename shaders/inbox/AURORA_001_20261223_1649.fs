/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Anisotropic northern lights aurora curtain loop",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uHeight", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.1, "MAX": 0.7 },
    { "NAME": "uIntensity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.4, "MAX": 2.5 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float hash21(vec2 p) {
    return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453123);
}

float noise2D(vec2 p) {
    vec2 i = floor(p);
    vec2 f = fract(p);
    vec2 u = f * f * (3.0 - 2.0 * f);
    return mix(mix(hash21(i), hash21(i + vec2(1.0, 0.0)), u.x),
               mix(hash21(i + vec2(0.0, 1.0)), hash21(i + vec2(1.0, 1.0)), u.x), u.y);
}

float fbmAniso(vec2 p) {
    float v = 0.0, a = 0.5;
    for (int i = 0; i < 4; i++) {
        v += a * noise2D(p);
        p = vec2(p.x * 2.1, p.y * 1.4 + 0.3);
        a *= 0.5;
    }
    return v;
}

vec3 auroraPalette(float t) {
    vec3 a = vec3(0.02, 0.15, 0.12);
    vec3 b = vec3(0.35, 0.55, 0.45);
    vec3 c = vec3(0.8, 1.2, 1.0);
    vec3 d = vec3(0.15, 0.45, 0.75);
    return a + b * cos(6.2831853 * (c * t + d));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopT = mod(TIME * uSpeed, 8.0) * 0.78539816;
    vec2 circ = vec2(cos(loopT), sin(loopT));
    
    float midReact = pow(clamp(uAudioMid + audioMed, 0.0, 1.0), 2.5);
    
    vec3 accumCol = vec3(0.0);
    
    for (int i = 0; i < 3; i++) {
        float fi = float(i);
        vec2 p = vec2(uv.x * uScale + fi * 1.3 + circ.x * 0.4, uv.y * 0.25 + circ.y * 0.2);
        float n = fbmAniso(p);
        
        float baseElevation = -0.3 + fi * 0.18 + sin(uv.x * 2.5 + loopT + fi) * 0.12;
        float curtainY = uv.y - baseElevation;
        
        if (curtainY > 0.0) {
            float sharpness = exp(-curtainY * (4.5 / max(uHeight, 0.05)));
            float rayFlicker = fbmAniso(vec2(uv.x * (uScale * 3.0), uv.y * 0.8 + loopT * 0.5));
            float intensity = sharpness * (n * 0.7 + rayFlicker * 0.5) * uIntensity;
            
            vec3 col = auroraPalette(float(i) * 0.3 + intensity * 0.5);
            accumCol += col * intensity;
        }
    }
    
    accumCol += accumCol * midReact * 1.8;
    accumCol = clamp(accumCol, 0.0, 1.0);
    
    gl_FragColor = vec4(accumCol, 1.0);
}
