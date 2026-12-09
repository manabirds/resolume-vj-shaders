/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-speed EDM Festival Neon Gate Tunnel",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gateDensity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "twist", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "beamWidth", "TYPE": "float", "DEFAULT": 0.035, "MIN": 0.01, "MAX": 0.08 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.95, 1.0, 1.0] },
    { "NAME": "secondaryColor", "TYPE": "color", "DEFAULT": [1.0, 0.05, 0.65, 1.0] }
  ]
}*/

mat2 rot(float a) {
    float c = cos(a), s = sin(a);
    return mat2(c, -s, s, c);
}

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float sdHexagon(vec2 p, float r) {
    const vec3 k = vec3(-0.866025404, 0.5, 0.577350269);
    p = abs(p);
    p -= 2.0 * min(dot(k.xy, p), 0.0) * k.xy;
    p -= vec2(clamp(p.x, -k.z * r, k.z * r), r);
    return length(p) * sign(p.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
    vec3 col = vec3(0.0);
    
    // Audio beat drive & motion
    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 3.0);
    float zSpeed = (TIME * speed * 2.5) + (audioBass * 0.2) + (beat * 0.15);
    
    // Multi-plane perspective tunnel raycast
    float rLen = length(uv);
    float fovScale = 0.85;
    
    // Step through 24 depth slices (near to far)
    for (int i = 1; i <= 24; i++) {
        float fi = float(i);
        // Depth offset with periodic wrap
        float z = mod(fi * 0.35 * (1.0 / gateDensity) - zSpeed, 8.4) + 0.35;
        if (z <= 0.2) continue;
        
        // Perspective projection
        vec2 p = (uv * z) / fovScale;
        
        // Twist & mirror symmetry
        float rotAngle = sin(z * 0.4 + TIME * 0.5) * twist + (audioMed * 0.15);
        p = rot(rotAngle) * p;
        
        // Hexagonal neon gate frame
        float baseRadius = 0.95 + 0.08 * sin(z * 2.0 + TIME);
        float dHex = abs(sdHexagon(p, baseRadius)) - (beamWidth * 0.5);
        
        // Cross-struts / diamond spikes
        vec2 pDiag = abs(p);
        float dCross = abs(pDiag.x + pDiag.y - (baseRadius * 1.15)) * 0.7071 - (beamWidth * 0.35);
        float d = min(dHex, dCross);
        
        // Pulse & glow attenuation with distance
        float depthFade = smoothstep(8.4, 1.2, z) * smoothstep(0.3, 0.8, z);
        float glow = (beamWidth / (max(d, 0.0001) + beamWidth * 1.8)) * depthFade;
        float core = smoothstep(beamWidth, 0.0, d) * depthFade;
        
        // Dual complementary EDM color mixing
        float mixFactor = 0.5 + 0.5 * sin(z * 1.2 + TIME * 1.5);
        vec3 gateCol = mix(primaryColor.rgb, secondaryColor.rgb, mixFactor);
        
        // Audio reactive brightness boost
        float boost = 1.0 + (audioBass * 0.8) + (beat * 0.5);
        col += (gateCol * glow * glowIntensity * 1.2 + vec3(core) * 0.8) * boost;
    }
    
    // Central volumetric warp core
    float coreGlow = 0.025 / (rLen + 0.04);
    coreGlow *= (0.6 + 0.4 * beat + audioHigh * 0.5);
    col += primaryColor.rgb * coreGlow * glowIntensity;
    
    // Hue shift adjustment
    if (hueShift > 0.001) {
        vec3 hsv = vec3(0.0);
        // Simple hue offset
        float maxC = max(col.r, max(col.g, col.b));
        float minC = min(col.r, min(col.g, col.b));
        float delta = maxC - minC;
        if (delta > 0.0001) {
            float h = 0.0;
            if (maxC == col.r) h = mod((col.g - col.b) / delta, 6.0);
            else if (maxC == col.g) h = (col.b - col.r) / delta + 2.0;
            else h = (col.r - col.g) / delta + 4.0;
            h = fract(h / 6.0 + hueShift);
            col = hsv2rgb(vec3(h, delta / maxC, maxC));
        }
    }
    
    // Tone compress highlights to avoid blown-out whites
    col = col / (1.0 + col * 0.35);
    
    // Layer 3 overlay alpha calculation (never dim lasers)
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}