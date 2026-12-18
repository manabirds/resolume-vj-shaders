/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uHeight", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.1, "MAX": 0.7 },
    { "NAME": "uIntensity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.4, "MAX": 2.5 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float hash12(vec2 p) {
    return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453123);
}

float noise(vec2 p) {
    vec2 i = floor(p);
    vec2 f = fract(p);
    f = f * f * (3.0 - 2.0 * f);
    return mix(mix(hash12(i), hash12(i + vec2(1.0, 0.0)), f.x),
               mix(hash12(i + vec2(0.0, 1.0)), hash12(i + vec2(1.0, 1.0)), f.x), f.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
    vec2 loopVec = vec2(cos(t), sin(t));
    
    float midReact = pow(clamp(uAudioMid + audioMed, 0.0, 1.0), 2.5);
    vec3 finalCol = vec3(0.0);
    
    for (int i = 0; i < 4; i++) {
        float fi = float(i);
        vec2 cuv = uv;
        cuv.x += fi * 0.45 + loopVec.x * 0.2;
        
        float baseWave = sin(cuv.x * uScale + t + fi) * uHeight * 0.3;
        float curtainBase = -0.25 + fi * 0.12 + baseWave;
        
        float n = noise(vec2(cuv.x * uScale * 1.5 + loopVec.x, cuv.y * 0.6 + loopVec.y * 0.5));
        float nFBM = n * 0.6 + noise(vec2(cuv.x * uScale * 3.0, cuv.y * 1.2)) * 0.4;
        
        float dist = cuv.y - curtainBase;
        if (dist > 0.0) {
            float fade = exp(-dist * 4.5) * (0.6 + 0.4 * nFBM);
            float edge = smoothstep(0.0, 0.08, dist);
            float lum = fade * edge;
            
            vec3 pal = 0.5 + 0.5 * cos(6.28318 * (vec3(0.25, 0.5, 0.8) + fi * 0.18 + dist * 0.5));
            finalCol += pal * lum * uIntensity;
        }
    }
    
    finalCol *= (1.0 + midReact * 1.5);
    finalCol = finalCol / (finalCol + vec3(0.9));
    gl_FragColor = vec4(finalCol, 1.0);
}
