/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer4 / Main Visual] Sacred geometry kaleidoscopic mandala with infinite polygonal depth and symmetry.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 10.0 }, { "NAME": "uPetals", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0 }, { "NAME": "uGlowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uAudioBass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    
    float segment = 6.2831853 / uPetals;
    a = mod(a + t * 0.2, segment) - segment * 0.5;
    vec2 st = vec2(cos(a), sin(a)) * r * uScale;
    
    float d = length(st - vec2(1.0, 0.0));
    float pattern = sin(d * 10.0 - t * 4.0) * 0.5 + 0.5;
    pattern *= smoothstep(1.5, 0.2, r);
    
    float audio = shapeAudio(uAudioBass);
    vec3 col = vec3(0.0, 0.6, 1.0) * pattern;
    col += vec3(1.0, 0.2, 0.6) * smoothstep(0.8, 0.0, abs(d - 0.5)) * (1.0 + audio * 1.5);
    
    col *= uGlowIntensity;
    gl_FragColor = vec4(col, 1.0);
}
