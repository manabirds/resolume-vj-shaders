/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-speed neon hexagon tunnel rushing towards camera.",
  "CREDIT": "Resolume VJ Master",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "tunnelTwist", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "gateDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "neonThickness", "TYPE": "float", "DEFAULT": 0.05, "MIN": 0.01, "MAX": 0.15 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.4 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "pulseSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "laserBeams", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 1.5 }
  ]
}*/

mat2 rot(float a) {
    float c = cos(a), s = sin(a);
    return mat2(c, -s, s, c);
}

float hexDist(vec2 p) {
    p = abs(p);
    return max(abs(p.y), p.x * 0.8660254 + p.y * 0.5);
}

vec3 palette(float t) {
    vec3 c1 = vec3(0.05, 0.95, 1.0); // Electric Cyan
    vec3 c2 = vec3(1.0, 0.08, 0.58); // Hot Magenta
    vec3 col = mix(c1, c2, sin(t * 6.28318) * 0.5 + 0.5);
    float h = hueShift * 6.28318;
    return col * rot(h).x + vec3(col.y, col.z, col.x) * sin(h) * 0.3;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    vec3 finalColor = vec3(0.0);
    
    float t = TIME * speed * 3.5;
    float pulse = 1.0 + 0.12 * sin(TIME * pulseSpeed * 4.0);
    
    // 3D Ray projection through tunnel
    float zStep = 0.08 / gateDensity;
    float fov = 1.1;
    
    for (float i = 1.0; i < 28.0; i += 1.0) {
        // Depth slices rushing towards camera
        float z = mod(i * zStep - t * 0.6, 2.5) + 0.1;
        if (z < 0.15) continue;
        
        vec2 p = uv * z * fov;
        float twist = (1.5 - z) * tunnelTwist * 1.5;
        p = rot(twist) * p;
        
        // Hexagonal neon frame
        float dHex = abs(hexDist(p) - (0.65 * pulse));
        float ringGlow = neonThickness / (dHex + 0.008);
        ringGlow = smoothstep(0.0, 3.5, ringGlow);
        
        // Longitudinal structural laser ribs along edges
        float angle = atan(p.y, p.x);
        float ribs = abs(sin(angle * 3.0));
        float ribGlow = smoothstep(0.92, 0.99, ribs) * laserBeams * (0.02 / (length(p) + 0.05));
        
        // Dynamic color & fog attenuation
        vec3 col = palette((i / 28.0) + (TIME * 0.1));
        float depthFade = smoothstep(2.6, 0.25, z);
        
        finalColor += col * (ringGlow * 1.1 + ribGlow * 1.8) * depthFade;
    }
    
    // Central high-energy vanishing point core
    float coreDist = length(uv);
    vec3 coreCol = palette(0.5) * (0.015 / (coreDist + 0.03)) * glowIntensity;
    finalColor += coreCol;
    
    // Tone mapping and punchy festival contrast
    finalColor *= glowIntensity * 0.85;
    finalColor = finalColor / (1.0 + finalColor * 0.45);
    finalColor = pow(finalColor, vec3(1.15));
    
    gl_FragColor = vec4(finalColor, 1.0);
}