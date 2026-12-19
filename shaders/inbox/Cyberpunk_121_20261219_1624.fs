/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Mainstage EDM Concert Laser Fan Overlay",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uLaserBeams", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0 },
    { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.2, "MAX": 1.0 },
    { "NAME": "uFogDensity", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.1, "MAX": 1.5 },
    { "NAME": "uAudioBass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float bass = pow(clamp(uAudioBass, 0.0, 1.0), 2.5);
    
    vec2 p = uv;
    p.x = abs(p.x); // Perfect mirror symmetry
    
    vec2 origin = vec2(0.35, -0.45);
    vec2 d = p - origin;
    float angle = atan(d.x, d.y);
    float sweep = sin(t * 2.0) * uSpread;
    
    float beamCount = floor(uLaserBeams);
    float beamIndex = angle * beamCount * 0.8 + sweep;
    float beamLine = abs(fract(beamIndex) - 0.5);
    
    float intensity = exp(-beamLine * 22.0) * smoothstep(0.0, 0.4, length(d));
    float haze = (0.015 / (beamLine + 0.08)) * uFogDensity;
    
    vec3 cCyan = vec3(0.0, 1.0, 0.85);
    vec3 cMagenta = vec3(1.0, 0.05, 0.65);
    vec3 beamColor = mix(cCyan, cMagenta, sin(beamIndex * 0.8 + t + hueShift * 6.28318) * 0.5 + 0.5);
    
    vec3 col = beamColor * (intensity * 2.0 + haze) * (1.0 + bass * 1.5);
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.03, 0.1, luma);
    float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
    
    gl_FragColor = vec4(col, alpha);
}
