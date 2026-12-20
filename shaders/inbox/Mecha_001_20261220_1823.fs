/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gearTeeth", "TYPE": "float", "DEFAULT": 12.0, "MIN": 6.0, "MAX": 24.0 },
    { "NAME": "coreRadius", "TYPE": "float", "DEFAULT": 0.25, "MIN": 0.1, "MAX": 0.5 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.85, 1.0, 1.0] },
    { "NAME": "secondaryColor", "TYPE": "color", "DEFAULT": [1.0, 0.4, 0.0, 1.0] }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
    float audioPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * audioBass;
    
    vec3 col = vec3(0.0);
    
    // Outer Gear Ring
    float gear1 = sin(theta * gearTeeth + t) * 0.02 + 0.45;
    float d1 = abs(r - gear1) - 0.015;
    col += vec3(0.4, 0.45, 0.5) * smoothstep(0.005, 0.0, d1);
    
    // Inner Gear Ring (Reverse Rotation)
    float gear2 = sin(theta * (gearTeeth * 0.75) - t * 1.5) * 0.02 + 0.35;
    float d2 = abs(r - gear2) - 0.01;
    col += vec3(0.3, 0.35, 0.4) * smoothstep(0.005, 0.0, d2);
    
    // Plasma Core
    float coreD = length(uv) - (coreRadius + audioPulse * 0.05);
    float coreGlow = glowIntensity / (abs(coreD) * 30.0 + 0.1);
    vec3 coreCol = mix(primaryColor.rgb, secondaryColor.rgb, sin(t + r * 10.0) * 0.5 + 0.5);
    col += coreCol * coreGlow;
    
    // Crosshair Lock-on
    float cross = min(abs(uv.x), abs(uv.y));
    col += primaryColor.rgb * smoothstep(0.002, 0.0, cross) * step(r, 0.5) * 0.5;
    
    float luma = max(col.r, max(col.g, col.b));
    float alpha = clamp(luma * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
