/*{ "ISFVSN": "2.0", "TYPE": "AUTOMATIC", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Neon plasma sphere with audio reactive sparks.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.0, "MAX": 5.0 }, { "NAME": "uArcCount", "TYPE": "float", "DEFAULT": 9.0, "MIN": 4.0, "MAX": 10.0 }, { "NAME": "uTurbulence", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.2, "MAX": 2.5 }, { "NAME": "uRadius", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.3, "MAX": 1.2 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float high = shapeAudio(uAudioHigh);
    
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    vec3 col = vec3(0.0);
    float accum = 0.0;
    
    for (int i = 0; i < 10; i++) {
        if (float(i) < uArcCount) {
            float fi = float(i) * 0.785;
            float offset = fi + cos(t * 1.5 + fi) * uTurbulence;
            float distToArc = abs(mod(theta - offset + 3.14159, 6.2831853) - 3.14159);
            
            float jitter = cos(r * 25.0 + t * 4.0 - fi) * 0.06 * uTurbulence;
            float arc = smoothstep(0.06 + high * 0.04, 0.0, distToArc + jitter);
            
            float radialFalloff = smoothstep(uRadius, 0.0, r) * smoothstep(0.05, 0.25, r);
            accum += arc * radialFalloff;
        }
    }
    
    col += vec3(0.0, 0.9, 0.7) * accum;
    col += vec3(0.8, 0.1, 0.6) * accum * 0.9;
    col += vec3(1.0, 1.0, 1.0) * pow(accum, 2.0) * (1.2 + high);
    
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
