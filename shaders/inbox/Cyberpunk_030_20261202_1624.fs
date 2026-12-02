/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "laserDensity", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 24.0 },
    { "NAME": "tunnelSpeed", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "colorSpread", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.1, "MAX": 1.0 }
  ]
}*/

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
    float t = TIME * speed;
    
    vec3 finalColor = vec3(0.0);
    
    // High-speed Perspective Road Grid
    float pZ = 0.4 / (abs(uv.y + 0.55) + 0.02);
    vec2 pUv = vec2(uv.x * pZ, pZ + t * tunnelSpeed);
    float gridX = abs(fract(pUv.x) - 0.5);
    float gridY = abs(fract(pUv.y) - 0.5);
    float gridPattern = smoothstep(0.08, 0.0, min(gridX, gridY)) * step(-0.55, -uv.y);
    vec3 gridCol = hsv2rgb(vec3(hueShift + pZ * 0.05, 0.8, 1.0)) * gridPattern * glowIntensity;
    finalColor += gridCol * (1.0 / (pZ * 0.5 + 1.0));
    
    // Volumetric Stage Laser Beams
    float angle = atan(uv.x, uv.y);
    float dist = length(uv);
    
    for (float i = 0.0; i < 3.0; i++) {
        float beamId = floor((angle + 3.14159) / (6.28318 / laserDensity));
        float beamAngle = (beamId + 0.5) * (6.28318 / laserDensity) - 3.14159;
        float sweep = sin(t * 2.0 + beamId * 0.5 + i * 1.5) * 0.3;
        float laserDist = abs(sin(angle - beamAngle + sweep));
        
        float laser = 0.0015 / (laserDist + 0.001);
        laser *= smoothstep(0.05, 0.8, dist);
        
        float hue = fract(hueShift + beamId * (colorSpread * 0.1) + i * 0.25);
        vec3 laserCol = hsv2rgb(vec3(hue, 0.9, 1.0));
        finalColor += laserCol * laser * glowIntensity * 0.4;
    }
    
    // Central Pulsing Core Ring
    float ring = abs(sin(dist * 20.0 - t * 4.0));
    ring = smoothstep(0.85, 0.98, ring) * smoothstep(0.5, 0.1, dist);
    vec3 ringCol = hsv2rgb(vec3(hueShift + 0.3, 0.7, 1.0)) * ring * glowIntensity;
    finalColor += ringCol;
    
    // Highlight compression & dark background guarantee
    finalColor = clamp(finalColor, 0.0, 1.2);
    finalColor = vec3(1.0) - exp(-finalColor * 1.5);
    
    float luma = dot(finalColor, vec3(0.299, 0.587, 0.114));
    gl_FragColor = vec4(finalColor, luma);
}