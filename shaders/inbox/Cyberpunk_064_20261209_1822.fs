/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High impact EDM mainstage 3D neon hexagon tunnel loop for Layer 3 Add/Screen blend.",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.1, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "tunnelDensity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "twistAmount", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "pulseStrength", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] },
    { "NAME": "secondaryColor", "TYPE": "color", "DEFAULT": [1.0, 0.0, 0.6, 1.0] }
  ]
}*/

#define PI 3.14159265359

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float sdHexagon(in vec2 p, in float r) {
    const vec3 k = vec3(-0.866025404, 0.5, 0.577350269);
    p = abs(p);
    p -= 2.0 * min(dot(k.xy, p), 0.0) * k.xy;
    p -= vec2(clamp(p.x, -k.z * r, k.z * r), r);
    return length(p) * sign(p.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
    
    // Audio / Beat reactivity
    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * pulseStrength;
    float bassBoost = audioBass * 0.8;
    
    // Tunnel Perspective Transform
    float r = length(uv);
    float angle = atan(uv.y, uv.x);
    
    // Prevent camera origin intersection by scaling z
    float z = (1.0 / (r + 0.08)) * tunnelDensity;
    
    // Tunnel motion & Twist
    float t = TIME * speed * 2.0;
    z += t;
    angle += sin(z * 0.15 + t * 0.5) * twistAmount * 0.5;
    
    // Perspective 2D space inside tunnel
    vec2 p = vec2(cos(angle), sin(angle)) * (1.0 / (r + 0.08));
    
    // Repetition along tunnel length
    float cellZ = floor(z);
    float fractZ = fract(z) - 0.5;
    
    // Transform UV to create 3D Hexagon Ring Gates
    vec2 hexUV = vec2(p.x, p.y * 0.866);
    float hexScale = 1.8 + sin(cellZ * 0.5) * 0.3;
    float hexDist = abs(sdHexagon(hexUV, hexScale)) - 0.08;
    
    // Combine Z depth and shape for gate surface
    float d = max(hexDist, abs(fractZ) - 0.15);
    
    // Volumetric Glow Calculation
    float lineGlow = 0.015 / (abs(hexDist) + 0.005);
    float gateGlow = 0.02 / (max(0.001, d) + 0.01);
    float totalGlow = (lineGlow + gateGlow) * glowIntensity * (1.0 + beat + bassBoost);
    
    // Color Palette Interpolation
    float colorMix = sin(cellZ * 0.4 + TIME + angle * 2.0) * 0.5 + 0.5;
    vec3 col = mix(primaryColor.rgb, secondaryColor.rgb, colorMix);
    
    // Apply Hue Shift
    vec3 hsv = vec3(fract(hueShift + colorMix * 0.3), 0.85, 1.0);
    col = mix(col, hsv2rgb(hsv), 0.5);
    
    // Color application with fog distance attenuation
    float fog = smoothstep(20.0, 2.0, z - t);
    vec3 finalColor = col * totalGlow * fog;
    
    // Vignette / Center depth darkening
    finalColor *= smoothstep(0.02, 0.25, r);
    
    // Tone mapping to prevent extreme whiteout
    finalColor = finalColor / (1.0 + finalColor * 0.5);
    
    // High-contrast alpha for Layer 3 Add/Screen blending
    float alpha = clamp(max(finalColor.r, max(finalColor.g, finalColor.b)) * 1.3, 0.0, 1.0);
    
    gl_FragColor = vec4(finalColor, alpha);
}