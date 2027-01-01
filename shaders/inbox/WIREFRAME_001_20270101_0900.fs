/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Angular wireframe mountain flanks race past beneath a sharp horizon glow line, leaving an expansive pitch-black upper sky and sunken valley lane for unobstructed stage layering.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uGridDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 3.0 },
    { "NAME": "uMountainHeight", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uHorizonGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float horizonY = -0.05;
    float kick = shapeAudio(uAudioLow) * 0.4;
    
    vec3 col = vec3(0.0);
    
    // Horizon glow line
    float horizDist = abs(uv.y - horizonY);
    float horizGlow = exp(-horizDist * 35.0) * uHorizonGlow * (0.8 + kick * 0.5);
    col += vec3(0.1, 0.6, 1.0) * horizGlow * smoothstep(0.4, 0.0, abs(uv.x));
    
    if (uv.y < horizonY) {
        // Projective ground plane
        float depth = 1.0 / max(horizonY - uv.y, 0.001);
        vec2 p = vec2(uv.x * depth, depth);
        p.y -= mod(TIME * uSpeed * 4.0, 1000.0);
        
        // Mountain flanks: flank masking leaves center sunken valley clear
        float flank = smoothstep(0.4, 2.0, abs(p.x * 0.5));
        float elevation = (sin(p.x * 0.8) * cos(p.y * 0.3) * 0.5 + 
                           sin(p.x * 1.6 + p.y * 0.7) * 0.25) * uMountainHeight * flank;
        
        // Terrain-displaced coordinates
        vec2 gridCoord = (p + vec2(0.0, elevation * 1.5)) * (uGridDensity * 0.6);
        vec2 gFract = abs(fract(gridCoord - 0.5) - 0.5) / fwidth(gridCoord);
        float lineIntensity = 1.0 - min(min(gFract.x, gFract.y), 1.0);
        
        // Forward pulse waves
        float wavePulse = pow(sin(p.y * 0.15 - TIME * uSpeed * 2.0) * 0.5 + 0.5, 6.0) * (1.0 + kick * 2.0);
        
        // Depth attenuation
        float fog = exp(-depth * 0.04);
        vec3 wireCol = mix(vec3(0.0, 0.8, 1.0), vec3(0.9, 0.95, 1.0), wavePulse * 0.6);
        col += wireCol * (lineIntensity * 0.85 + wavePulse * 0.35) * fog;
    }
    
    // Side vignette
    col *= smoothstep(0.95, 0.65, abs(uv.x));
    col = col / (1.0 + col);
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
