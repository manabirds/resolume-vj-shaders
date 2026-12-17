/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uBeamCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 1.0, "MAX": 16.0 },
    { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uSharpness", "TYPE": "float", "DEFAULT": 18.0, "MIN": 4.0, "MAX": 40.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "beamColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] },
    { "NAME": "coreColor", "TYPE": "color", "DEFAULT": [0.95, 0.2, 0.6, 1.0] }
  ]
}*/
vec3 acesFilm(vec3 x) {
    return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
    float audioMod = pow(clamp(max(uAudioLow, audioBass), 0.0, 1.0), 2.5);
    
    vec3 accum = vec3(0.0);
    
    // Multiple sweeping laser scan fan beams
    for (float i = 0.0; i < 16.0; i++) {
        if (i >= uBeamCount) break;
        float seed = i * 1.618033;
        float ang = sin(t + seed) * uSpread;
        
        // Rotated beam normal
        vec2 n = vec2(cos(ang), sin(ang));
        float dist = abs(dot(uv, n));
        
        // Core laser & volumetric glow streak
        float sharp = uSharpness * (1.0 + audioMod * 0.4);
        float beamCore = exp(-dist * sharp * 2.5);
        float beamAura = exp(-dist * (sharp * 0.35)) * 0.4;
        
        // Length attenuation along scan vector
        float lengthFade = exp(-dot(uv, uv) * 1.8);
        
        vec3 colSlice = mix(beamColor.rgb, coreColor.rgb, sin(seed + t) * 0.5 + 0.5);
        accum += colSlice * (beamCore * 2.0 + beamAura) * lengthFade;
    }
    
    accum *= (1.0 + audioMod * 0.7);
    accum = acesFilm(accum);
    
    // Black-floor clipping for pure black overlay
    float luma = max(accum.r, max(accum.g, accum.b));
    accum *= smoothstep(0.03, 0.1, luma);
    
    float alpha = uAlphaMode ? clamp(max(accum.r, max(accum.g, accum.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(accum, alpha);
}
