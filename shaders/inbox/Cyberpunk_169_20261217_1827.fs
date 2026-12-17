/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-speed 3D perspective neon gate EDM tunnel",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gateDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.95, 1.0, 1.0] },
    { "NAME": "secondaryColor", "TYPE": "color", "DEFAULT": [1.0, 0.05, 0.65, 1.0] }
  ]
}*/
float sdHexagon(vec2 p, float r) {
    const vec3 k = vec3(-0.866025404, 0.5, 0.577350269);
    p = abs(p);
    p -= 2.0 * min(dot(k.xy, p), 0.0) * k.xy;
    p -= vec2(clamp(p.x, -k.z * r, k.z * r), r);
    return length(p) * sign(p.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);
    
    vec3 col = vec3(0.0);
    float timeZ = mod(TIME * speed * 2.0, 1.0);
    
    for (int i = 1; i <= 14; i++) {
        float fi = float(i) - timeZ;
        float z = fi * 0.45 / gateDensity;
        if (z <= 0.05) continue;
        
        vec2 p = uv * z;
        float hex = abs(sdHexagon(p, 0.45)) - 0.008;
        float glow = exp(-hex * 70.0);
        
        float colBlend = sin(fi * 0.5 + t) * 0.5 + 0.5;
        vec3 gateCol = mix(primaryColor.rgb, secondaryColor.rgb, colBlend);
        col += gateCol * (glow / (z * 1.5)) * glowIntensity;
    }
    
    col += vec3(0.05, 0.1, 0.2) * beat * (1.0 - length(uv));
    col = col / (col + vec3(1.0));
    col = clamp(col, 0.0, 1.0);
    
    gl_FragColor = vec4(col, 1.0);
}
