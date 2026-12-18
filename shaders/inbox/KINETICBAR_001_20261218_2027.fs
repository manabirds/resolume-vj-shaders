/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uBarCount", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 12.0 },
    { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.3, "MAX": 1.4 },
    { "NAME": "uStrobe", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float segDist(vec2 p, vec2 a, vec2 b) {
    vec2 pa = p - a, ba = b - a;
    float h = clamp(dot(pa, ba) / dot(ba, ba), 0.0, 1.0);
    return length(pa - ba * h);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
    vec2 p = vec2(abs(uv.x), uv.y);
    
    vec3 accumCol = vec3(0.0);
    float flash = pow(clamp(uAudioHigh + audioHigh, 0.0, 1.0), 2.5);
    
    for (int i = 0; i < 12; i++) {
        if (float(i) >= uBarCount) break;
        float fi = float(i);
        float xPos = (fi + 0.6) * (uSpread / uBarCount);
        float phaseOff = fi * 0.523;
        float yCenter = sin(t * 2.0 + phaseOff) * 0.22;
        float tilt = cos(t + phaseOff) * 0.35;
        
        vec2 a = vec2(xPos - tilt * 0.3, yCenter - 0.22);
        vec2 b = vec2(xPos + tilt * 0.3, yCenter + 0.22);
        float d = segDist(p, a, b);
        
        float strobeMod = step(0.5 * uStrobe, fract(sin(fi * 41.2 + t * 4.0) * 0.5 + 0.5));
        float glow = exp(-d * 32.0) * strobeMod;
        float core = smoothstep(0.015, 0.002, d) * strobeMod;
        
        vec3 barColor = mix(vec3(0.0, 0.8, 1.0), vec3(1.0, 0.7, 0.2), float(i) / uBarCount);
        accumCol += (vec3(1.0) * core * 1.5 + barColor * glow * 1.2) * (1.0 + flash * 2.0);
    }
    
    vec3 col = accumCol / (accumCol + vec3(1.0));
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
