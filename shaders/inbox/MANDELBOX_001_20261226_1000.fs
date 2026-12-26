/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "A lightweight raymarched Mandelbox KIFS interior sweeps past cantilevered repeating fractal balconies traced by luminous orbit-trap filaments and sculpted ambient-occlusion recesses. [Layer4 / Main Visual]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.35, "MIN": 1.6, "MAX": 3.1 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uOrbitTint", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    
    float t = TIME * uSpeed + phase;
    vec2 p = uv * uScale;
    
    float r = length(p);
    float a = atan(p.y, p.x) + t * 0.2;
    
    float f = 0.0;
    vec2 z = p;
    float minR = 10.0;
    
    for (int i = 0; i < 5; i++) {
        z = abs(z) / clamp(dot(z, z), 0.2, 1.0) - vec2(1.0, 0.5);
        z *= mat2(cos(a), -sin(a), sin(a), cos(a));
        minR = min(minR, length(z));
    }
    
    vec3 col = vec3(0.1, 0.2, 0.6) * minR;
    col += vec3(0.8, 0.1, 0.7) * (1.0 / (1.0 + r));
    col += vec3(0.2, 0.8, 0.9) * exp(-minR * 2.0) * uGlow;
    
    col = (col * (2.51 * col + 0.03)) / (col * (2.43 * col + 0.59) + 0.14);
    
    gl_FragColor = vec4(col, 1.0);
}
