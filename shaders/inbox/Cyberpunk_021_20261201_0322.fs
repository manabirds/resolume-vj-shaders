/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-energy Cyber Laser Grid Highway for EDM stages",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "gridDensity", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 30.0 },
    { "NAME": "laserIntensity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "tunnelSpeed", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.2, "MAX": 4.0 },
    { "NAME": "strobeFreq", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xyz, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
    float t = TIME * speed;
    
    // Perspective transformation for neon highway
    float pY = uv.y + 0.35;
    float depth = 1.0 / max(abs(pY), 0.01);
    vec2 gridUv = vec2(uv.x * depth, depth + t * tunnelSpeed);
    
    // Highway grid pattern
    vec2 g = abs(fract(gridUv * (gridDensity * 0.1) - 0.5) - 0.5) / fwidth(gridUv * (gridDensity * 0.1));
    float gridLine = min(g.x, g.y);
    float gridPattern = 1.0 - min(gridLine, 1.0);
    gridPattern *= smoothstep(0.0, 0.15, abs(pY)); // Fade at horizon
    gridPattern *= exp(-depth * 0.15); // Distance fog
    
    // Sweeping Volumetric Lasers
    float lasers = 0.0;
    for(int i = 0; i < 4; i++) {
        float fi = float(i);
        float angle = sin(t * 1.5 + fi * 1.57) * 0.8;
        float laserDir = uv.x * cos(angle) - (uv.y - 0.2) * sin(angle);
        float laserDist = abs(laserDir);
        lasers += 0.003 / (laserDist + 0.002) * step(0.0, -uv.y + 0.4);
    }
    
    // Pulsing central shockwave
    float r = length(uv);
    float wave = sin(r * 20.0 - t * 8.0);
    float ring = smoothstep(0.02, 0.0, abs(wave)) * exp(-r * 2.0);
    
    // Coloration
    vec3 baseHue = hsv2rgb(vec3(fract(hueShift + t * 0.05), 0.85, 1.0));
    vec3 laserHue = hsv2rgb(vec3(fract(hueShift + 0.33 + t * 0.1), 0.9, 1.0));
    
    vec3 finalColor = vec3(0.0);
    finalColor += gridPattern * baseHue * glowIntensity;
    finalColor += lasers * laserHue * laserIntensity * 0.4;
    finalColor += ring * baseHue * laserIntensity;
    
    // Optional controlled strobe/pulse modifier (DEFAULT 0.0)
    if (strobeFreq > 0.01) {
        finalColor *= mix(1.0, step(0.5, sin(t * strobeFreq * 30.0)), strobeFreq);
    }
    
    // Soft Highlight Compression & Black Background enforcement
    finalColor = clamp(finalColor, 0.0, 2.0);
    finalColor = finalColor / (1.0 + finalColor * 0.5);
    
    // Layer 3: Pure black negative space & Alpha based on luminosity
    float alpha = clamp(max(max(finalColor.r, finalColor.g), finalColor.b), 0.0, 1.0);
    
    gl_FragColor = vec4(finalColor, alpha);
}