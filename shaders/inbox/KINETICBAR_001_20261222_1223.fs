/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Kinetic Stage Lighting Rig",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uBarCount", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 12.0 },
    { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.3, "MAX": 1.4 },
    { "NAME": "uStrobe", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float sdCapsule(vec2 p, vec2 a, vec2 b, float r) {
    vec2 pa = p - a, ba = b - a;
    float h = clamp(dot(pa, ba) / dot(ba, ba), 0.0, 1.0);
    return length(pa - ba * h) - r;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    vec2 p = vec2(abs(uv.x), uv.y);
    
    float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
    vec3 col = vec3(0.0);
    float flash = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
    
    for (int i = 0; i < 12; i++) {
        if (float(i) >= uBarCount) break;
        float fi = float(i);
        float xPos = (fi + 0.5) * (uSpread / uBarCount);
        float phaseOffset = fi * 0.5;
        float yOff = sin(t + phaseOffset) * 0.15;
        float tilt = cos(t * 0.5 + phaseOffset) * 0.1;
        
        vec2 a = vec2(xPos - tilt, -0.25 + yOff);
        vec2 b = vec2(xPos + tilt,  0.25 + yOff);
        
        float d = sdCapsule(p, a, b, 0.005);
        float blink = 1.0;
        if (uStrobe > 0.01) {
            blink = step(0.5, fract(TIME * 6.0 + fi * 0.25 * uStrobe));
        }
        
        float core = smoothstep(0.006, 0.001, d);
        float glow = 0.008 / (max(d, 0.0001) + 0.005);
        
        vec3 barColor = mix(vec3(0.0, 0.8, 1.0), vec3(1.0, 0.7, 0.1), fi / uBarCount);
        col += (vec3(1.0) * core + barColor * glow) * blink;
    }
    
    col *= (1.0 + flash * 2.0);
    
    // ACES tonemapping
    col = (col * (2.51 * col + 0.03)) / (col * (2.43 * col + 0.59) + 0.14);
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
