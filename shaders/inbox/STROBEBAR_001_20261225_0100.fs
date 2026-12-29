/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Symmetric stage blinder strobe bar lighting array with LED dot quantization and audio reactivity.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uBarAngle", "TYPE": "float", "DEFAULT": 0.785, "MIN": -1.57, "MAX": 1.57 }, { "NAME": "uDotDensity", "TYPE": "float", "DEFAULT": 16.0, "MIN": 4.0, "MAX": 32.0 }, { "NAME": "uStrobeDuty", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.05, "MAX": 0.45 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }
float sdSegment(vec2 p, vec2 a, vec2 b) { vec2 pa = p - a, ba = b - a; float h = clamp(dot(pa, ba) / dot(ba, ba), 0.0, 1.0); return length(pa - ba * h); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float t = mod(TIME * uSpeed, 8.0) / 8.0;
    float tCirc = t * 6.2831853;
    
    vec2 uvMirr = vec2(abs(uv.x), uv.y);
    float c = cos(uBarAngle), s = sin(uBarAngle);
    mat2 rot = mat2(c, -s, s, c);
    vec2 p = rot * (uvMirr - vec2(0.25, 0.0));
    
    float d = sdSegment(p, vec2(0.0, -0.4), vec2(0.0, 0.4));
    float cellId = floor(p.y * uDotDensity + 0.5);
    float cellHash = fract(sin(cellId * 127.1 + floor(t * 8.0)) * 43758.5453);
    
    float audioKick = shapeAudio(audioBass);
    float audioHi = shapeAudio(audioHigh);
    float strobeGate = step(cellHash, uStrobeDuty + 0.5 * audioKick);
    
    float line = smoothstep(0.03, 0.005, d) * strobeGate;
    vec3 col = vec3(0.0);
    vec3 coreCol = mix(vec3(0.1, 0.8, 1.0), vec3(1.0, 1.0, 1.0), audioHi);
    vec3 haloCol = vec3(0.05, 0.1, 0.5) * uGlow;
    
    col += haloCol * smoothstep(0.15, 0.01, d) * (0.5 + 0.5 * strobeGate);
    col += coreCol * line * (1.5 + 2.0 * audioKick);
    
    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
