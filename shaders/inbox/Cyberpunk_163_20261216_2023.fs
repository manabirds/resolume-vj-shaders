/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-speed EDM festival 3D perspective neon tunnel loop",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gateDensity", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 16.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "tunnelTwist", "TYPE": "float", "DEFAULT": 0.3, "MIN": -1.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.95, 1.0, 1.0] },
    { "NAME": "secondaryColor", "TYPE": "color", "DEFAULT": [1.0, 0.05, 0.6, 1.0] }
  ]
}*/
float hexDist(vec2 p) {
    p = abs(p);
    return max(p.x * 0.8660254 + p.y * 0.5, p.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    if(r < 0.001) r = 0.001;
    
    float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * audioBass * 0.35;
    float loopT = mod(TIME * speed, 8.0) / 8.0;
    float zSpeed = loopT * gateDensity + (phase * gateDensity * 0.25);
    
    float z = 1.0 / r + zSpeed;
    float gateIdx = floor(z);
    float zFrac = fract(z);
    
    float a = atan(uv.y, uv.x) + sin(z * 0.2 + loopT * 6.2831853) * tunnelTwist;
    vec2 pLocal = vec2(cos(a), sin(a)) * (1.0 / zFrac);
    
    float hexD = hexDist(pLocal);
    float ringEdge = abs(hexD - (1.2 + beatPulse));
    float gateBeam = 0.035 / (ringEdge + 0.02);
    
    // Volumetric fan laser blades
    float fan = abs(sin(a * 3.0 + loopT * 6.2831853));
    fan = pow(fan, 16.0) * smoothstep(0.8, 0.0, r);
    
    float colorMix = sin(gateIdx * 1.5 + hueShift * 6.2831853) * 0.5 + 0.5;
    vec3 gateCol = mix(primaryColor.rgb, secondaryColor.rgb, colorMix);
    
    vec3 col = gateBeam * gateCol * smoothstep(0.05, 0.4, r);
    col += fan * mix(secondaryColor.rgb, primaryColor.rgb, 0.4) * 2.0;
    
    // Fog / horizon glow
    col += gateCol * 0.15 / (r + 0.2);
    col *= glowIntensity * (1.0 + audioVolume * 0.5);
    
    gl_FragColor = vec4(col, 1.0);
}
