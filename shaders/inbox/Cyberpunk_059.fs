/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Mainstage EDM Festival neon 3D perspective tunnel with mirror symmetry.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 10.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.xy.x, RENDERSIZE.xy.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    
    float audioBoost = shapeAudio(uAudioLow);
    
    vec2 p = uv / (abs(uv.yx) + 0.1);
    float r = length(uv);
    float angle = atan(uv.y, uv.x);
    
    float depth = fract(1.0 / (r + 0.05) - t * 2.0);
    float gate = smoothstep(0.4, 0.5, abs(fract(angle * 2.0 / 3.14159) - 0.5));
    
    vec3 col = vec3(0.0);
    float line = smoothstep(0.02, 0.0, abs(fract(depth * uScale) - 0.5) - 0.1);
    col += vec3(0.0, 0.9, 1.0) * line * gate * (1.0 + audioBoost * 3.0);
    col += vec3(1.0, 0.0, 0.6) * (1.0 - smoothstep(0.0, 0.5, r)) * 0.3;
    
    col *= uGlev;
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    gl_FragColor = vec4(col, 1.0);
}
