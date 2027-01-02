/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer4 / Main Visual] An infinite non-Euclidean {3,8} hyperbolic tiling shrinks recursively toward the circular boundary limit, bound by a gleaming metallic golden rim that frames the tessellated void.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.6, "MAX": 1.6 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uHueStep", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapedFft(float rawFft, float timeVal, float freqHz) { float idleLfo = 0.22 + 0.14 * sin(timeVal * freqHz * 6.2831853); return clamp(max(rawFft, idleLfo), 0.0, 1.0); }
vec2 invertCircle(vec2 p, vec2 center, float radius) { vec2 d = p - center; float r2 = max(dot(d, d), 1e-5); return center + d * (radius * radius / r2); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0);
    float bass = shapedFft(audioBass, TIME, 1.5) * uAudioGain;
    
    uv *= (1.0 - bass * 0.1) * uScale;
    float r = length(uv);
    
    vec3 col = vec3(0.0);
    if (r < 0.995) {
        vec2 p = uv;
        float invCount = 0.0;
        for (int i = 0; i < 10; i++) {
            if (length(p) > 1.0) break;
            p = invertCircle(p, vec2(1.2, 0.0), 1.0);
            p = vec2(p.x * 0.8 - p.y * 0.6, p.x * 0.6 + p.y * 0.8);
            invCount += 1.0;
        }
        
        float pat = sin(p.x * 12.0 + t * 2.0) * cos(p.y * 12.0 - t * 2.0);
        vec3 baseCol = 0.5 + 0.5 * cos(invCount * uHueStep + vec3(0.0, 2.0, 4.0));
        col = baseCol * abs(pat) * uGlow * 2.0;
    }
    
    // Golden rim boundary
    float rim = abs(r - 0.98);
    float rimMask = smoothstep(0.02, 0.0, rim);
    vec3 goldCol = vec3(1.0, 0.85, 0.4) * 3.0;
    col = mix(col, goldCol, rimMask);
    
    col = acesApprox(col);
    gl_FragColor = vec4(col, 1.0);
}
