/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Dynamic RGB chromatic split waves and fast scrolling neon cyber data-streams for main visual loop.",
  "CREDIT": "Expert VJ Shader Programmer",
  "CATEGORIES": ["Glitch", "Source", "Cyberpunk"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 15.0 },
    { "NAME": "uGlitchIntensity", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
    vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
    vec2 p = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    
    float loopProgress = mod(TIME * uSpeed * 0.125, 1.0);
    float t = loopProgress * 6.2831853;
    
    float bass = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float high = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
    
    // Slice displacement
    float sliceY = floor(uv.y * 40.0 + t * 5.0);
    float sliceNoise = fract(sin(sliceY * 12.9898 + t) * 43758.5453);
    float glitchOffset = step(0.85, sliceNoise) * (uGlitchIntensity + bass * 0.5) * 0.1;
    
    vec2 uvR = uv + vec2(glitchOffset + high * 0.02, 0.0);
    vec2 uvG = uv + vec2(0.0, glitchOffset);
    vec2 uvB = uv + vec2(-glitchOffset - bass * 0.02, 0.0);
    
    // Neon data streams
    float gridR = step(0.9, fract(uvR.x * uScale + t * 2.0) * fract(uvR.y * 20.0 - t * 4.0));
    float gridG = step(0.9, fract(uvG.x * uScale + t * 2.0 + 0.1) * fract(uvG.y * 20.0 - t * 4.0));
    float gridB = step(0.9, fract(uvB.x * uScale + t * 2.0 + 0.2) * fract(uvB.y * 20.0 - t * 4.0));
    
    // Cyber background pattern
    float bg = sin(p.x * 10.0 + t) * cos(p.y * 10.0 - t);
    
    vec3 col = vec3(0.0);
    col.r = gridR * 1.5 + abs(bg) * 0.2;
    col.g = gridG * 1.8 + abs(bg) * 0.3;
    col.b = gridB * 2.0 + abs(bg) * 0.4;
    
    // Scanlines
    float scanline = 0.8 + 0.2 * sin(gl_FragCoord.y * 3.14159);
    col *= scanline;
    
    col = (1.0 - exp(-col * 1.3));
    gl_FragColor = vec4(col, 1.0);
}
