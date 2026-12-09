/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-impact EDM festival 3D neon hexagon tunnel loop with audio responsiveness.",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "tunnelScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "gateDensity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "twistAmount", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] },
    { "NAME": "secondaryColor", "TYPE": "color", "DEFAULT": [1.0, 0.0, 0.6, 1.0] }
  ]
}*/

#define PI 3.14159265359

mat2 rot(float a) {
    float s = sin(a), c = cos(a);
    return mat2(c, -s, s, c);
}

float sdHexagon(in vec2 p, in float r) {
    const vec3 k = vec3(-0.866025404, 0.5, 0.577350269);
    p = abs(p);
    p -= 2.0 * min(dot(k.xy, p), 0.0) * k.xy;
    p -= vec2(clamp(p.x, -k.z * r, k.z * r), r);
    return length(p) * sign(p.y);
}

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
    
    // Audio reaction & beat pulse
    float bPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0);
    float audioImpact = max(audioBass, audioVolume) * 0.5 + bPulse * 0.5;
    
    // Camera perspective set-up (keeping origin clean)
    vec3 ro = vec3(0.0, 0.0, 0.0);
    vec3 rd = normalize(vec3(uv, 1.0 / tunnelScale));
    
    vec3 finalCol = vec3(0.0);
    float zSpeed = TIME * speed * 4.0 + phase * 2.0;
    
    // Volumetric Neon Pass
    float accumGlow = 0.0;
    const int STEPS = 32;
    
    for (int i = 0; i < STEPS; i++) {
        float z = float(i) * 0.4 + 0.5;
        float zPos = z - mod(zSpeed, 0.4 * gateDensity);
        
        if (zPos <= 0.1) continue;
        
        vec3 p = ro + rd * zPos;
        
        // Mirror symmetry and twisting tunnel along Z
        p.xy = abs(p.xy);
        p.xy *= rot(zPos * twistAmount * 0.5 + TIME * 0.2);
        
        // Hexagonal Gate SDF
        float hexSize = 0.6 + sin(zPos * 0.5 - TIME) * 0.1 + audioImpact * 0.15;
        float d = abs(sdHexagon(p.xy, hexSize)) - 0.02; // Gate rim thickness
        
        // Distance attenuation & bloom glow generation
        float glow = 0.008 / (max(d, 0.0001) + 0.003 * zPos);
        glow *= exp(-zPos * 0.25); // Fog fade
        
        accumGlow += glow;
        
        // Color interpolation based on depth and inputs
        float mixFact = sin(zPos * 0.8 + TIME * 2.0 + hueShift * 6.28) * 0.5 + 0.5;
        vec3 gateCol = mix(primaryColor.rgb, secondaryColor.rgb, mixFact);
        
        // Dynamic hue shift offset per gate depth
        gateCol = mix(gateCol, hsv2rgb(vec3(mixFact + hueShift, 0.9, 1.0)), 0.3);
        
        finalCol += gateCol * glow * (1.0 + audioImpact * 0.8);
    }
    
    // Apply glow master intensity
    finalCol *= glowIntensity;
    
    // Central Core Spotlight Beam
    float centerDist = length(uv);
    float coreBeam = exp(-centerDist * (6.0 - audioImpact * 2.0));
    finalCol += primaryColor.rgb * coreBeam * (0.6 + audioImpact * 0.6);
    
    // Soft Highlight Compression to avoid whiteout
    finalCol = finalCol / (1.0 + finalCol * 0.5);
    
    // Layer 4 / Full frame color result
    float alpha = clamp(max(finalCol.r, max(finalCol.g, finalCol.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(finalCol, alpha);
}