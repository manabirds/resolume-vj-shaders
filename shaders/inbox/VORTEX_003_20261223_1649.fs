/*{ "ISFVSN": "2.0", "TYPE": "AUTOMATIC", "DESCRIPTION": "[Layer4 / Main Visual] Logarithmic spiral plasma vortex with audio reactive surge.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uArms", "TYPE": "float", "DEFAULT": 4.0, "MIN": 2.0, "MAX": 8.0 }, { "NAME": "uSpiral", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.4, "MAX": 2.8 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float bass = shapeAudio(uAudioLow);
    
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    float logSpiral = log(max(r, 0.001)) * uSpiral - theta * uArms - t * 2.0;
    float plasma = sin(logSpiral) * cos(r * 10.0 - t * 4.0);
    float pattern = pow(1.0 - abs(plasma), 2.5);
    
    vec3 col = vec3(0.0);
    col += vec3(0.0, 0.7, 1.0) * pattern * uGlow;
    col += vec3(0.5, 0.1, 0.9) * pattern * uGlow * 0.8;
    col += vec3(1.0, 0.8, 0.2) * pow(pattern, 3.0) * (0.5 + bass);
    
    col *= smoothstep(1.2, 0.2, r);
    
    gl_FragColor = vec4(col, 1.0);
}
