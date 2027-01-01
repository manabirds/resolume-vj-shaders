/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "A kaleidoscopic sacred geometry mandala opens into an infinite recursive polygonal neon tunnel.", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.01, "MAX": 0.1 }, { "NAME": "uSides", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapedFft(float rawFft, float timeVal, float freqHz) { float idleLfo = 0.22 + 0.14 * sin(timeVal * freqHz * 6.2831853); return clamp(max(rawFft, idleLfo), 0.0, 1.0); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    
    float loopProgress = mod(TIME * speed * 0.1, 1.0);
    float t = loopProgress * 6.2831853;
    float bass = shapedFft(audioBass, TIME, 1.5);
    
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    float aSeg = 6.2831853 / uSides;
    float foldedTheta = abs(mod(theta + t * 0.2, aSeg) - aSeg * 0.5);
    vec2 p = vec2(cos(foldedTheta), sin(foldedTheta)) * r;
    
    float z = mod(log(r) - t * 0.5, 1.0);
    float d = abs(p.y - 0.3 * (1.0 + bass));
    float tunnel = smoothstep(uGlow, 0.0, d) / (z + 0.2);
    
    vec3 col = vec3(0.1, 0.6, 1.0) * tunnel + vec3(0.8, 0.2, 0.9) * (1.0 - z);
    col = acesApprox(col);
    
    gl_FragColor = vec4(col, 1.0);
}
